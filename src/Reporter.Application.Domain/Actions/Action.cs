using System;

namespace Reporter.Application.Domain.Actions;

public record Action(ActionId ActionId, ActionType Type, DateTime Date);