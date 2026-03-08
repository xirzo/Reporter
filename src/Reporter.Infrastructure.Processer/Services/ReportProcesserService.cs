using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Reporter.Application.Contracts.Reports;
using Reporter.Application.Contracts.Reports.Dtos;
using Reporter.Application.Contracts.Reports.Operations;
using Reporter.Application.Contracts.Reports.Queries;
using Reporter.Infrastructure.Processer.Settings;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Reporter.Infrastructure.Processer.Services;

internal class ReportProcesserService : BackgroundService
{
    private readonly IReportService _reportService;
    private readonly ReportProcesserSettings _settings;
    private readonly ILogger<ReportProcesserService> _logger;

    public ReportProcesserService(
        IReportService reportService,
        ReportProcesserSettings settings,
        ILogger<ReportProcesserService> logger)
    {
        _reportService = reportService;
        _settings = settings;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (stoppingToken.IsCancellationRequested is false)
        {
            IEnumerable<ReportDto> reportsBatch = (await _reportService.QueryAsync(
                ReportDtoQuery.Build(builder =>
                    builder.WithStatus("Processing")),
                stoppingToken)).Take(_settings.BatchSize);

            await Parallel.ForEachAsync(
                reportsBatch,
                new ParallelOptions
                    { MaxDegreeOfParallelism = _settings.ThreadsCount, CancellationToken = stoppingToken },
                async (report, cancellationToken) =>
                {
                    CalculateReport.Response response =
                        await _reportService.CalculateReportAsync(
                            new CalculateReport.Request(report.RegistrationId),
                            cancellationToken);

                    switch (response)
                    {
                        case CalculateReport.Response.PersistenceFailure persistenceFailure:
                            _logger.LogError(persistenceFailure.Message);
                            break;
                        case CalculateReport.Response.ReportNotFound:
                            _logger.LogError(
                                "Report with RegistrationId {RegistrationId} not found",
                                report.RegistrationId);
                            break;
                    }
                });

            _logger.LogInformation("Reports batch processed successfully");
            await Task.Delay(_settings.ReprocessPeriod, stoppingToken);
        }
    }
}