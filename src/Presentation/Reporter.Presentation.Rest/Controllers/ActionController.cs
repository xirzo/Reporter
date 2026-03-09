using Microsoft.AspNetCore.Mvc;
using Reporter.Application.Contracts.Actions;
using Reporter.Application.Contracts.Actions.Operations;
using Reporter.Presentation.Rest.Models;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Reporter.Presentation.Rest.Controllers;

[ApiController]
[Route("api/actions")]
internal class ActionController : ControllerBase
{
    private readonly IActionService _actionService;

    public ActionController(IActionService actionService)
    {
        _actionService = actionService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateActionModel model,
        CancellationToken cancellationToken)
    {
        CreateAction.Response response = await _actionService.CreateActionAsync(
            new CreateAction.Request(model.ActionType, model.ItemId, model.Date),
            cancellationToken);

        return response switch
        {
            CreateAction.Response.InvalidActionType => BadRequest("Invalid action type"),
            CreateAction.Response.PersistenceFailure persistenceFailure => StatusCode(500, persistenceFailure.Message),
            CreateAction.Response.Success success => CreatedAtAction(
                nameof(Create),
                new { success.Action.ActionId },
                success.Action.ItemId),
            _ => throw new UnreachableException(),
        };
    }
}