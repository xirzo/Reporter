namespace Reporter.Application.Domain;

public readonly record struct ReportId(long Value)
{
    public static readonly ReportId Default = new(0);
}