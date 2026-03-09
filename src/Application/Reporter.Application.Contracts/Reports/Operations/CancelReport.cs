using Reporter.Application.Contracts.Reports.Dtos;

namespace Reporter.Application.Contracts.Reports.Operations;

public static class CancelReport
{
    public record Request(long ReportId);

    public abstract record Response
    {
        public sealed record Success(ReportDto Report) : Response;

        public sealed record ReportNotFound : Response;

        public sealed record PersistenceFailure(string Message) : Response;
    }
}