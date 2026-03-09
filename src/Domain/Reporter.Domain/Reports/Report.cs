using Reporter.Domain.Items;
using Reporter.Domain.ValueObjects;
using System;

namespace Reporter.Domain.Reports;

public record Report(
    RegistrationId RegistrationId,
    ItemId ItemId,
    DateTime StartTime,
    DateTime EndTime,
    ReportStatus Status,
    Ratio? Ratio,
    PaymentsCount? PaymentsCount);