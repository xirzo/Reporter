using Reporter.Application.Abstractions.Persistence;
using Reporter.Application.Abstractions.Persistence.Queries;
using Reporter.Application.Contracts.Actions;
using Reporter.Application.Contracts.Actions.Dtos;
using Reporter.Application.Contracts.Actions.Operations;
using Reporter.Application.Contracts.Actions.Queries;
using Reporter.Application.Domain.Actions;
using Reporter.Application.Domain.Items;
using Reporter.Application.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Action = Reporter.Application.Domain.Actions.Action;

namespace Reporter.Application.Services;

internal class ActionService : IActionService
{
    private readonly IPersistenceContext _persistenceContext;

    public ActionService(IPersistenceContext persistenceContext)
    {
        _persistenceContext = persistenceContext;
    }

    public async Task<CreateAction.Response> CreateActionAsync(
        CreateAction.Request request,
        CancellationToken cancellationToken)
    {
        if (Enum.TryParse(request.ActionType, out ActionType actionType) is false)
        {
            return new CreateAction.Response.InvalidActionType();
        }

        var newAction = new Action(ActionId.Default(), new ItemId(request.ItemId), actionType, request.Date);

        try
        {
            Action addedAction = await _persistenceContext.ActionRepository.AddAsync(newAction, cancellationToken);
            return new CreateAction.Response.Success(addedAction.MapToDto());
        }
        catch (Exception exception)
        {
            return new CreateAction.Response.PersistenceFailure(exception.Message);
        }
    }

    public async Task<IEnumerable<ActionDto>> QueryAsync(ActionDtoQuery query, CancellationToken cancellationToken)
    {
        return (await _persistenceContext.ActionRepository.QueryAsync(
                ActionQuery.Build(builder =>
                    builder.WithItemIds(query.ItemIds.Select(x => new ItemId(x)))
                        .WithStartDate(query.StartDate)
                        .WithEndDate(query.EndDate)),
                cancellationToken)).Select(action => action.MapToDto())
            .AsEnumerable();
    }
}