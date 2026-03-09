using Reporter.Application.Abstractions.Caching.Repositories;
using Reporter.Application.Abstractions.Persistence;
using Reporter.Application.Abstractions.Persistence.Queries;
using Reporter.Application.Contracts.Reports;
using Reporter.Application.Contracts.Reports.Dtos;
using Reporter.Application.Contracts.Reports.Operations;
using Reporter.Application.Contracts.Reports.Queries;
using Reporter.Application.Mapping;
using Reporter.Domain.Actions;
using Reporter.Domain.Items;
using Reporter.Domain.Reports;
using Reporter.Domain.ValueObjects;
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
    private readonly ICacheReportRepository _cacheReportRepository;

    public ReportService(IPersistenceContext persistenceContext, ICacheReportRepository cacheReportRepository)
    {
        _persistenceContext = persistenceContext;
        _cacheReportRepository = cacheReportRepository;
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

        Report? cachedReport =
            await _cacheReportRepository.FindAsync(new RegistrationId(request.Registrationid), cancellationToken);

        if (cachedReport is not null)
        {
            return new CreateReport.Response.Success(cachedReport.MapToDto());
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
            new RegistrationId(request.Registrationid),
            new ItemId(request.ItemId),
            request.StartTime,
            request.EndTime,
            ReportStatus.Processing,
            null,
            null);

        try
        {
            Report addedReport = await _persistenceContext.ReportRepository.AddAsync(newReport, cancellationToken);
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
                builder.WithRegistrationId(new RegistrationId(request.RegistrationId))),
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

        Report newReport = report with
        {
            Status = ReportStatus.Done,
            Ratio = new Ratio((double)viewsCount / paymentsCount),
            PaymentsCount = new PaymentsCount(paymentsCount),
        };

        await _persistenceContext.ReportRepository.UpdateAsync(newReport, cancellationToken);
        await _cacheReportRepository.SetAsync(newReport, cancellationToken);

        return new CalculateReport.Response.Success(newReport.MapToDto());
    }

    public async Task<IEnumerable<ReportDto>> QueryAsync(ReportDtoQuery query, CancellationToken cancellationToken)
    {
        return (await _persistenceContext.ReportRepository.QueryAsync(
                ReportQuery.Build(builder =>
                    builder.WithRegistrationIds(query.RegistrationIds.Select(id => new RegistrationId(id)))
                        .WithStartDate(query.StartDate)
                        .WithEndDate(query.EndDate)
                        .WithStatuses(query.Statuses.Select(status => Enum.Parse<ReportStatus>(status, true)))),
                cancellationToken)).Select(x => x.MapToDto())
            .AsEnumerable();
    }
}