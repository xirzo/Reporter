using Reporter.Application.Contracts.Actions.Operations;
using System.Threading;
using System.Threading.Tasks;

namespace Reporter.Application.Contracts.Actions;

public interface IActionService
{
    Task<CreateAction.Response> CreateActionAsync(CreateAction.Request request, CancellationToken cancellationToken);
}