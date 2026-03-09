using Reporter.Domain.Registrations;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Reporter.Application.Abstractions.Caching.Repositories;

public interface ICacheRegistrationRepository
{
    Task SetAsync(Registration registration, CancellationToken cancellationToken);

    Task<Registration?> FindAsync(RegistrationId registrationId, CancellationToken cancellationToken);

    Task<IEnumerable<Registration>> FindAllAsync(
        IEnumerable<RegistrationId> registrationIds,
        CancellationToken cancellationToken);
}