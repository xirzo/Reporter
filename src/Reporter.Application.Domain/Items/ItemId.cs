namespace Reporter.Application.Domain.Items;

public readonly record struct ItemId(long Value)
{
    public static ItemId Default() => new(0);
}