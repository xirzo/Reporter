using Reporter.Application.Contracts.Reports.Models;
using System;

namespace Reporter.Application.Contracts.Reports.Operations;

public static class CreateReport
{
    public record Request(
        long ReportId,
        DateTime StartTime,
        TimeSpan Duration);

    public abstract record Response
    {
        public sealed record Success(ReportDto Report) : Response;
    }
}