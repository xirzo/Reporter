using System;

namespace Reporter.Application.Contracts.Actions.Dtos;

public record ActionDto(long ActionId, string Type, long ItemId, DateTime Date);