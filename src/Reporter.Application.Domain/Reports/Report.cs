using Reporter.Application.Domain.Items;
using Reporter.Application.Domain.ValueObjects;
using System;

namespace Reporter.Application.Domain.Reports;

public record Report(
    RegistrationId RegistrationId,
    ItemId ItemId,
    DateTime StartTime,
    DateTime EndTime,
    ReportStatus Status,
    Ratio? Ratio,
    PaymentsCount? PaymentsAmount);