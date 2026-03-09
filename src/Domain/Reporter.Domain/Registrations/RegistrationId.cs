namespace Reporter.Domain.Registrations;

public readonly record struct RegistrationId(long Value)
{
    public static readonly RegistrationId Default = new(0);

    public override string ToString()
    {
        return Value.ToString();
    }
}