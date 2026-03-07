using Reporter.Application.Domain.Actions;
using System.Threading;
using System.Threading.Tasks;

namespace Reporter.Application.Abstractions.Persistence.Repositories;

public interface IActionRepository
{
    Task<Action> AddAsync(Action action, CancellationToken cancellationToken);
}