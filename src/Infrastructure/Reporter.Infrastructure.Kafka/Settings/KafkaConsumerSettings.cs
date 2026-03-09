namespace Reporter.Infrastructure.Kafka.Settings;

internal class KafkaConsumerSettings
{
    public string BootstrapServers { get; set; } = string.Empty;

    public string Topic { get; set; } = string.Empty;

    public string GroupId { get; set; } = string.Empty;
}