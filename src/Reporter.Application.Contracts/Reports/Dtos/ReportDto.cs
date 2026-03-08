using System;

namespace Reporter.Application.Contracts.Reports.Dtos;

public sealed record ReportDto(
    long RegistrationId,
    long ItemId,
    DateTime StartTime,
    DateTime EndTime,
    string Status,
    double? Ratio,
    long? PaymentsAmount);