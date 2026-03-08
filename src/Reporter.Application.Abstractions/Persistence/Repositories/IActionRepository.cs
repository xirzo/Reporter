using Reporter.Application.Abstractions.Persistence.Queries;
using Reporter.Application.Domain.Actions;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Reporter.Application.Abstractions.Persistence.Repositories;

public interface IActionRepository
{
    Task<Action> AddAsync(Action action, CancellationToken cancellationToken);

    Task<IEnumerable<Action>> QueryAsync(ActionQuery query, CancellationToken cancellationToken);
}