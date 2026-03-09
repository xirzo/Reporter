using System;

namespace Reporter.Infrastructure.CancellationCollector.Settings;

public class CancellationCollectorSettings
{
    public TimeSpan CollectInterval { get; set; } = TimeSpan.FromHours(24);

    public int BatchSize { get; set; } = 128;

    public int ThreadsCount { get; set; } = 4;
}