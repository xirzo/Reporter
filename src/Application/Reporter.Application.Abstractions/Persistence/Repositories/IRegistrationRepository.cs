using Reporter.Application.Abstractions.Persistence.Queries;
using Reporter.Domain.Registrations;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Reporter.Application.Abstractions.Persistence.Repositories;

public interface IRegistrationRepository
{
    Task<Registration> AddAsync(Registration registration, CancellationToken cancellationToken);

    Task<IEnumerable<Registration>> QueryAsync(RegistrationQuery query, CancellationToken cancellationToken);
}