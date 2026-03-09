using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Reporter.Application.Contracts.Reports;
using Reporter.Application.Contracts.Reports.Dtos;
using Reporter.Application.Contracts.Reports.Operations;
using Reporter.Application.Contracts.Reports.Queries;
using Reporter.Infrastructure.CancellationCollector.Settings;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Reporter.Infrastructure.CancellationCollector.Services;

public class CancellationCollectorService : BackgroundService
{
    private readonly IReportService _reportService;
    private readonly CancellationCollectorSettings _settings;
    private readonly ILogger<CancellationCollectorService> _logger;

    public CancellationCollectorService(
        IReportService reportService,
        CancellationCollectorSettings settings,
        ILogger<CancellationCollectorService> logger)
    {
        _reportService = reportService;
        _settings = settings;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Cancellation collector service started");

        while (stoppingToken.IsCancellationRequested is false)
        {
            IEnumerable<ReportDto> reports = (await _reportService.QueryAsync(
                ReportDtoQuery.Build(builder =>
                    builder.WithOrderByReportId(ReportDtoQuery.Order.Ascending).WithStatus("Processing")),
                stoppingToken)).Take(_settings.BatchSize);

            await Parallel.ForEachAsync(
                reports,
                new ParallelOptions
                    { MaxDegreeOfParallelism = _settings.ThreadsCount, CancellationToken = stoppingToken },
                async (report, cancellationToken) =>
                {
                    CalculateReport.Response response =
                        await _reportService.CalculateReportAsync(
                            new CalculateReport.Request(report.ReportId),
                            cancellationToken);

                    switch (response)
                    {
                        case CalculateReport.Response.PersistenceFailure persistenceFailure:
                            _logger.LogError(
                                $"Failed to cancel report with id {report.ReportId} due to persistence failure: {persistenceFailure.Message}");
                            break;
                        case CalculateReport.Response.ReportNotFound:
                            _logger.LogError($"Report with id {report.ReportId} not found");
                            break;
                        case CalculateReport.Response.Success:
                            _logger.LogInformation(
                                $"Cancelling report with id {report.ReportId} due to time interval ending");
                            break;
                    }
                });

            await Task.Delay(_settings.CollectInterval, stoppingToken);
        }

        _logger.LogInformation("Cancellation collector service stopped");
    }
}