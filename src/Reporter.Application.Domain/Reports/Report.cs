using Reporter.Application.Domain.Items;
using System;

namespace Reporter.Application.Domain.Reports;

public record Report(RegistrationId RegistrationId, ItemId ItemId, DateTime StartTime, DateTime EndTime);