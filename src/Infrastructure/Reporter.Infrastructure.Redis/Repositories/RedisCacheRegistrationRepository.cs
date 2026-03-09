using Microsoft.Extensions.Caching.Distributed;
using Reporter.Application.Abstractions.Caching.Repositories;
using Reporter.Domain.Registrations;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Reporter.Infrastructure.Redis.Repositories;

public class RedisCacheRegistrationRepository : ICacheRegistrationRepository
{
    private readonly IDistributedCache _cache;

    public RedisCacheRegistrationRepository(IDistributedCache cache)
    {
        _cache = cache;
    }

    public async Task SetAsync(Registration registration, CancellationToken cancellationToken)
    {
        await _cache.SetStringAsync(
            registration.RegistrationId.ToString(),
            JsonSerializer.Serialize(registration),
            cancellationToken);
    }

    public async Task<Registration?> FindAsync(RegistrationId registrationId, CancellationToken cancellationToken)
    {
        string? registrationString = await _cache.GetStringAsync(registrationId.ToString(), cancellationToken);

        if (registrationString is null)
        {
            return null;
        }

        return JsonSerializer.Deserialize<Registration>(registrationString);
    }

    public async Task<IEnumerable<Registration>> FindAllAsync(
        IEnumerable<RegistrationId> registrationIds,
        CancellationToken cancellationToken)
    {
        var ids = registrationIds.ToList();

        var registrations = new List<Registration>(ids.Count);

        foreach (RegistrationId registrationId in ids)
        {
            string? registrationString = await _cache.GetStringAsync(registrationId.ToString(), cancellationToken);

            if (registrationString is null)
            {
                continue;
            }

            Registration? registration = JsonSerializer.Deserialize<Registration>(registrationId.ToString());

            if (registration is null)
            {
                continue;
            }

            registrations.Add(registration);
        }

        return registrations;
    }
}