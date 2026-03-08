using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Reporter.Application.Contracts.Reports;
using Reporter.Infrastructure.Processer.Settings;
using System.Threading;
using System.Threading.Tasks;

namespace Reporter.Infrastructure.Processer.Services;

internal class ReportProcesserService : BackgroundService
{
#pragma warning disable IDE0052
    private readonly IReportService _reportService;
#pragma warning restore IDE0052
    private readonly ReportProcesserSettings _settings;

    public ReportProcesserService(
        IReportService reportService,
        ReportProcesserSettings settings)
    {
        _reportService = reportService;
        _settings = settings;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (stoppingToken.IsCancellationRequested is false)
        {
            await Task.Delay(_settings.ReprocessPeriod, stoppingToken);
        }
    }
}