using Reporter.Application.Abstractions.Persistence;
using Reporter.Application.Contracts.Actions.Operations;
using Reporter.Application.Services;
using Reporter.Domain.Actions;
using Reporter.Domain.Items;
using Action = Reporter.Domain.Actions.Action;

namespace Reporter.Application.Tests;

public class ActionServiceTest
{
    [Fact]
    public async Task CreateActionAsync_InvalidActionType_ReturnsInvalidActionType()
    {
        // Arrange
        IPersistenceContext persistenceContext = Substitute.For<IPersistenceContext>();
        var actionService = new ActionService(persistenceContext);
        var request = new CreateAction.Request("Bla-bla-bla...", 0, DateTime.UtcNow);

        // Act
        CreateAction.Response response = await actionService.CreateActionAsync(request, CancellationToken.None);

        // Assert
        Assert.NotNull(response as CreateAction.Response.InvalidActionType);
    }

    [Fact]
    public async Task CreateActionAsync_ValidAction_ReturnsSameAction()
    {
        // Arrange
        var action = new Action(ActionId.Default(), new ItemId(0), ActionType.View, DateTime.UtcNow);
        IPersistenceContext persistenceContext = Substitute.For<IPersistenceContext>();
        persistenceContext.ActionRepository.AddAsync(Arg.Any<Action>(), Arg.Any<CancellationToken>())
            .Returns(action);
        var actionService = new ActionService(persistenceContext);
        var request = new CreateAction.Request(action.Type.ToString(), action.ItemId.Value, action.Date);

        // Act
        CreateAction.Response response = await actionService.CreateActionAsync(request, CancellationToken.None);

        // Assert
        var success = response as CreateAction.Response.Success;
        Assert.NotNull(success);
        Assert.Equal(action.ActionId.Value, success.Action.ActionId);
        Assert.Equal(action.ItemId.Value, success.Action.ItemId);
        Assert.Equal(action.Type.ToString(), success.Action.Type);
        Assert.Equal(action.Date, success.Action.Date);
    }
}