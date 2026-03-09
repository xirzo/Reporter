using Reporter.Application.Abstractions.Persistence.Queries;
using Reporter.Application.Abstractions.Persistence.Repositories;
using Reporter.Domain.Registrations;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Reporter.Infrastructure.Npgsql.Repositories;

public class NpgsqlRegistrationRepository : IRegistrationRepository
{
    public Task<Registration> AddAsync(Registration registration, CancellationToken cancellationToken)
    {
        throw new System.NotImplementedException();
    }

    public Task<IEnumerable<Registration>> QueryAsync(RegistrationQuery query, CancellationToken cancellationToken)
    {
        throw new System.NotImplementedException();
    }
}