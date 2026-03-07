using Reporter.Application.Contracts.Actions.Dtos;
using Reporter.Application.Contracts.Actions.Operations;
using Reporter.Application.Contracts.Actions.Queries;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Reporter.Application.Contracts.Actions;

public interface IActionService
{
    Task<CreateAction.Response> CreateActionAsync(CreateAction.Request request, CancellationToken cancellationToken);

    Task<IEnumerable<ActionDto>> QueryAsync(ActionDtoQuery query, CancellationToken cancellationToken);
}