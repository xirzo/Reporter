using System;

namespace Reporter.Infrastructure.Processer.Settings;

internal class ReportProcesserSettings
{
    public TimeSpan ReprocessPeriod { get; set; } = TimeSpan.FromMinutes(1);

    public int BatchSize { get; set; } = 128;

    public int ThreadsCount { get; set; } = 4;
}