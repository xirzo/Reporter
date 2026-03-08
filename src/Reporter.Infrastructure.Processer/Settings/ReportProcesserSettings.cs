using System;

namespace Reporter.Infrastructure.Processer.Settings;

internal class ReportProcesserSettings
{
    public TimeSpan ReprocessPeriod { get; set; } = TimeSpan.FromMinutes(10);
}