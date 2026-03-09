namespace Reporter.Domain.Reports;

public readonly record struct ReportId(long Value)
{
    public static readonly ReportId Default = new(0);

    public override string ToString()
    {
        return Value.ToString();
    }
}