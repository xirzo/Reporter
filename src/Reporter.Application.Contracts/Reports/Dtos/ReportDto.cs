using System;

namespace Reporter.Application.Contracts.Reports.Dtos;

public sealed record ReportDto(long ReportId, DateTime StartTime, DateTime EndTime);