using Reporter.Application.Domain.Items;
using System;

namespace Reporter.Application.Domain.Actions;

public record Action(ActionId ActionId, ItemId ItemId, ActionType Type, DateTime Date);