using Reporter.Application.Contracts.Actions.Dtos;
using System;

namespace Reporter.Application.Contracts.Actions.Operations;

public static class CreateAction
{
    public record Request(string ActionType, long ItemId, DateTime Date);

    public abstract record Response
    {
        public sealed record InvalidActionType : Response;

        public sealed record PersistenceFailure(string Message) : Response;

        public sealed record Success(ActionDto Action) : Response;
    }
}