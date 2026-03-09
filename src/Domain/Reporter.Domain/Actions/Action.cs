using Reporter.Domain.Items;
using System;

namespace Reporter.Domain.Actions;

public record Action(ActionId ActionId, ItemId ItemId, ActionType Type, DateTime Date);