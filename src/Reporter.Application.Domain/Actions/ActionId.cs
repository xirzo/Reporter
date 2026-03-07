namespace Reporter.Application.Domain.Actions;

public readonly record struct ActionId(long Value)
{
    public static ActionId Default() => new(0);
}