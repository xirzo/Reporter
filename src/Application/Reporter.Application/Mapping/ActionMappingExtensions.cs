using Reporter.Application.Contracts.Actions.Dtos;
using Action = Reporter.Application.Domain.Actions.Action;

namespace Reporter.Application.Mapping;

public static class ActionMappingExtensions
{
    public static ActionDto MapToDto(this Action action)
    {
        return new ActionDto(action.ActionId.Value, action.Type.ToString(), action.ItemId.Value, action.Date);
    }
}