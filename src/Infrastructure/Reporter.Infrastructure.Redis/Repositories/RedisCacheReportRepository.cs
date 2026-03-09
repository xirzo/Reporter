using Microsoft.Extensions.Caching.Distributed;
using Reporter.Application.Abstractions.Caching.Repositories;
using Reporter.Domain.Reports;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Reporter.Infrastructure.Redis.Repositories;

internal class RedisCacheReportRepository : ICacheReportRepository
{
    private readonly IDistributedCache _cache;

    public RedisCacheReportRepository(IDistributedCache cache)
    {
        _cache = cache;
    }

    public async Task SetAsync(Report report, CancellationToken cancellationToken)
    {
        await _cache.SetStringAsync(
            report.ReportId.ToString(),
            JsonSerializer.Serialize(report),
            cancellationToken);
    }

    public async Task<Report?> FindAsync(ReportId reportId, CancellationToken cancellationToken)
    {
        string? reportString = await _cache.GetStringAsync(reportId.ToString(), cancellationToken);

        if (reportString is null)
        {
            return null;
        }

        return JsonSerializer.Deserialize<Report>(reportString);
    }
}