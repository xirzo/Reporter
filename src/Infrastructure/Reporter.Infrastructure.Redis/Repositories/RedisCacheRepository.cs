using Microsoft.Extensions.Caching.Distributed;
using Reporter.Application.Abstractions.Caching.Repositories;
using Reporter.Application.Domain.Reports;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Reporter.Infrastructure.Redis.Repositories;

public class RedisCacheRepository : ICacheReportRepository
{
    private readonly IDistributedCache _cache;

    public RedisCacheRepository(IDistributedCache cache)
    {
        _cache = cache;
    }

    public async Task SetAsync(Report report, CancellationToken cancellationToken)
    {
        await _cache.SetStringAsync(
            report.RegistrationId.ToString(),
            JsonSerializer.Serialize(report),
            cancellationToken);
    }

    public async Task<Report?> FindAsync(RegistrationId registrationId, CancellationToken cancellationToken)
    {
        string? reportString = await _cache.GetStringAsync(registrationId.ToString(), cancellationToken);

        if (reportString is null)
        {
            return null;
        }

        return JsonSerializer.Deserialize<Report>(reportString);
    }
}