using Reporter.Application.Contracts.Reports.Dtos;
using System;

namespace Reporter.Application.Contracts.Reports.Operations;

public static class CreateReport
{
    public record Request(
        long Registrationid,
        long ItemId,
        DateTime StartTime,
        DateTime EndTime);

    public abstract record Response
    {
        public sealed record Success(ReportDto Report) : Response;

        public sealed record InvalidTimeRange : Response;

        public sealed record FutureTimeRange : Response;

        public sealed record PersistenceFailure(string Message) : Response;
    }
}