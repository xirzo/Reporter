using System;

namespace Reporter.Application.Contracts.Reports.Models;

public sealed record ReportDto(long Id, DateTime StartTime, TimeSpan Duration);