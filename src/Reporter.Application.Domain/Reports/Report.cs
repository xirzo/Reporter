using System;

namespace Reporter.Application.Domain;

public record Report(ReportId ReportId, DateTime StartTime, TimeSpan Duration);