using Reporter.Application.Abstractions.Caching.Repositories;
using Reporter.Domain.Registrations;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Reporter.Infrastructure.Redis.Repositories;

public class RedisCacheRegistrationRepository : ICacheRegistrationRepository
{
    public Task SetAsync(Registration registration, CancellationToken cancellationToken)
    {
        throw new System.NotImplementedException();
    }

    public Task<Registration?> FindAsync(RegistrationId registrationId, CancellationToken cancellationToken)
    {
        throw new System.NotImplementedException();
    }

    public Task<IEnumerable<Registration>> FindAllAsync(IEnumerable<RegistrationId> registrationIds, CancellationToken cancellationToken)
    {
        throw new System.NotImplementedException();
    }
}