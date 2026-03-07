using System;

namespace Reporter.Application.Contracts.Actions.Queries;

public sealed record ActionDtoQuery(long[] ItemIds, DateTime? StartDate, DateTime? EndDate);