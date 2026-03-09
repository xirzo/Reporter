using Reporter.Application.Abstractions.Caching;
using Reporter.Application.Abstractions.Persistence;
using Reporter.Application.Abstractions.Persistence.Queries;
using Reporter.Application.Contracts.Reports;
using Reporter.Application.Contracts.Reports.Dtos;
using Reporter.Application.Contracts.Reports.Operations;
using Reporter.Application.Contracts.Reports.Queries;
using Reporter.Application.Mapping;
using Reporter.Domain.Actions;
using Reporter.Domain.Items;
using Reporter.Domain.Registrations;
using Reporter.Domain.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Action = Reporter.Domain.Actions.Action;

namespace Reporter.Application.Services;

internal class ReportService : IReportService
{
    private readonly IPersistenceContext _persistenceContext;
    private readonly ICacheContext _cacheContext;

    public ReportService(IPersistenceContext persistenceContext, ICacheContext cacheContext)
    {
        _persistenceContext = persistenceContext;
        _cacheContext = cacheContext;
    }

    public async Task<CreateReport.Response> CreateReportAsync(
        CreateReport.Request request,
        CancellationToken cancellationToken)
    {
        if (request.StartTime >= request.EndTime)
        {
            return new CreateReport.Response.InvalidTimeRange();
        }

        if (request.StartTime >= DateTime.UtcNow)
        {
            return new CreateReport.Response.FutureTimeRange();
        }

        Registration? existingRegistration = await _cacheContext.RegistrationRepository.FindAsync(
            new RegistrationId(request.Registrationid),
            cancellationToken) ?? (await _persistenceContext.RegistrationRepository.QueryAsync(
            RegistrationQuery.Build(builder =>
                builder.WithRegistrationId(new RegistrationId(request.Registrationid))),
            cancellationToken)).SingleOrDefault();

        if (existingRegistration is not null)
        {
            Report? cachedReport =
                await _cacheContext.ReportRepository.FindAsync(
                    existingRegistration.ReportId,
                    cancellationToken);

            if (cachedReport is not null)
            {
                return new CreateReport.Response.Success(cachedReport.MapToDto());
            }
        }

        Report? existingReport;

        try
        {
            existingReport = (await _persistenceContext.ReportRepository.QueryAsync(
                ReportQuery.Build(builder =>
                    builder.WithItemId(new ItemId(request.ItemId))
                        .WithStartDate(request.StartTime)
                        .WithEndDate(request.EndTime)),
                cancellationToken)).SingleOrDefault();
        }
        catch (Exception exception)
        {
            return new CreateReport.Response.PersistenceFailure(exception.Message);
        }

        if (existingReport is not null)
        {
            return new CreateReport.Response.Success(existingReport.MapToDto());
        }

        var newReport = new Report(
            ReportId.Default,
            new ItemId(request.ItemId),
            request.StartTime,
            request.EndTime,
            ReportStatus.Processing,
            null,
            null);

        try
        {
            Report addedReport = await _persistenceContext.ReportRepository.AddAsync(newReport, cancellationToken);

            if (existingRegistration is null)
            {
                var newRegistration = new Registration(RegistrationId.Default, addedReport.ReportId);
                Registration addedRegistration =
                    await _persistenceContext.RegistrationRepository.AddAsync(newRegistration, cancellationToken);
                await _cacheContext.RegistrationRepository.SetAsync(addedRegistration, cancellationToken);
            }

            return new CreateReport.Response.Success(addedReport.MapToDto());
        }
        catch (Exception exception)
        {
            return new CreateReport.Response.PersistenceFailure(exception.Message);
        }
    }

    public async Task<CalculateReport.Response> CalculateReportAsync(
        CalculateReport.Request request,
        CancellationToken cancellationToken)
    {
        Report? report = (await _persistenceContext.ReportRepository.QueryAsync(
            ReportQuery.Build(builder =>
                builder.WithReportId(new ReportId(request.ReportId))),
            cancellationToken)).SingleOrDefault();

        if (report is null)
        {
            return new CalculateReport.Response.ReportNotFound();
        }

        List<Action> actions;

        try
        {
            actions = (await _persistenceContext.ActionRepository.QueryAsync(
                ActionQuery.Build(builder =>
                    builder.WithItemId(report.ItemId)),
                cancellationToken)).ToList();
        }
        catch (Exception exception)
        {
            return new CalculateReport.Response.PersistenceFailure(exception.Message);
        }

        long viewsCount = actions.LongCount(x => x.Type == ActionType.View);
        long paymentsCount = actions.LongCount(x => x.Type == ActionType.Payment);

        report.Calculate(viewsCount, paymentsCount);

        await _persistenceContext.ReportRepository.UpdateAsync(report, cancellationToken);
        await _cacheContext.ReportRepository.SetAsync(report, cancellationToken);

        return new CalculateReport.Response.Success(report.MapToDto());
    }

    public async Task<CancelReport.Response> CancelReportAsync(
        CancelReport.Request request,
        CancellationToken cancellationToken)
    {
        Report? cachedReport =
            await _cacheContext.ReportRepository.FindAsync(
                new ReportId(request.ReportId),
                cancellationToken);

        if (cachedReport is not null)
        {
            cachedReport.Cancel();

            try
            {
                await _persistenceContext.ReportRepository.AddAsync(cachedReport, cancellationToken);
            }
            catch (Exception exception)
            {
                return new CancelReport.Response.PersistenceFailure(exception.Message);
            }

            return new CancelReport.Response.Success(cachedReport.MapToDto());
        }

        Report? existingReport = (await _persistenceContext.ReportRepository.QueryAsync(
            ReportQuery.Build(builder => builder.WithReportId(new ReportId(request.ReportId))),
            cancellationToken)).SingleOrDefault();

        if (existingReport is null)
        {
            return new CancelReport.Response.ReportNotFound();
        }

        existingReport.Cancel();

        try
        {
            await _persistenceContext.ReportRepository.AddAsync(existingReport, cancellationToken);
        }
        catch (Exception exception)
        {
            return new CancelReport.Response.PersistenceFailure(exception.Message);
        }

        return new CancelReport.Response.Success(existingReport.MapToDto());
    }

    public async Task<IEnumerable<ReportDto>> QueryAsync(ReportDtoQuery query, CancellationToken cancellationToken)
    {
        var cachedRegistrations = (await _cacheContext.RegistrationRepository.FindAllAsync(
            query.RegistrationIds.Select(id => new RegistrationId(id)),
            cancellationToken)).ToList();

        IEnumerable<Registration> registrations = cachedRegistrations.Count > 0
            ? cachedRegistrations
            : await _persistenceContext.RegistrationRepository.QueryAsync(
                RegistrationQuery.Build(builder =>
                    builder.WithRegistrationIds(query.RegistrationIds.Select(id => new RegistrationId(id)))),
                cancellationToken);

        IEnumerable<ReportId> reportIds = registrations.Select(x => x.ReportId);

        return (await _persistenceContext.ReportRepository.QueryAsync(
                ReportQuery.Build(builder =>
                    builder.WithReportIds(reportIds)
                        .WithStartDate(query.StartDate)
                        .WithEndDate(query.EndDate)
                        .WithStatuses(query.Statuses.Select(status => Enum.Parse<ReportStatus>(status, true)))),
                cancellationToken)).Select(x => x.MapToDto())
            .AsEnumerable();
    }
}