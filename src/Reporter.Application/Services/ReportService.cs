using Reporter.Application.Abstractions.Persistence;
using Reporter.Application.Abstractions.Persistence.Queries;
using Reporter.Application.Contracts.Reports;
using Reporter.Application.Contracts.Reports.Dtos;
using Reporter.Application.Contracts.Reports.Operations;
using Reporter.Application.Contracts.Reports.Queries;
using Reporter.Application.Domain.Items;
using Reporter.Application.Domain.Reports;
using Reporter.Application.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Reporter.Application.Services;

internal class ReportService : IReportService
{
    private readonly IPersistenceContext _persistenceContext;

    public ReportService(IPersistenceContext persistenceContext)
    {
        _persistenceContext = persistenceContext;
    }

    public async Task<CreateReport.Response> CreateReportAsync(
        CreateReport.Request request,
        CancellationToken cancellationToken)
    {
        if (request.StartTime >= request.EndTime)
        {
            return new CreateReport.Response.InvalidTimeRange();
        }

        if (request.StartTime >= DateTime.Now || request.EndTime >= DateTime.Now)
        {
            return new CreateReport.Response.FutureTimeRange();
        }

        var newReport = new Report(
            new RegistrationId(request.ReportId),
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

    public async Task<IEnumerable<ReportDto>> QueryAsync(ReportDtoQuery query, CancellationToken cancellationToken)
    {
        return (await _persistenceContext.ReportRepository.QueryAsync(
                ReportQuery.Build(builder =>
                    builder.WithRegistrationIds(query.RegistrationIds.Select(id => new RegistrationId(id)))
                        .WithStartDate(query.StartDate)
                        .WithEndDate(query.EndDate)),
                cancellationToken)).Select(x => x.MapToDto())
            .AsEnumerable();
    }
}