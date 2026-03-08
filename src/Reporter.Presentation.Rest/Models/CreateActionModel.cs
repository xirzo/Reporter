using System;

namespace Reporter.Presentation.Rest.Models;

public class CreateActionModel
{
    public string ActionType { get; set; } = string.Empty;

    public long ItemId { get; set; }

    public DateTime Date { get; set; }
}