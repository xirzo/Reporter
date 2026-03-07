using System;

namespace Reporter.Application.Contracts.Actions.Operations;

public static class CreateAction
{
    public record Request(string ActionType, long ItemId, DateTime Date);

    public record Response(long ActionId);
}