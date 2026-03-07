using Reporter.Application.Domain.Items;
using System;

namespace Reporter.Application.Domain.Reports;

public record Report(ReportId ReportId, ItemId ItemId, DateTime StartTime, TimeSpan Duration);