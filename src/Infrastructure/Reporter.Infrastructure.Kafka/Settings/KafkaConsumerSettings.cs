namespace Reporter.Infrastructure.Kafka.Settings;

public class KafkaConsumerSettings
{
    public string BootstrapServers { get; set; } = string.Empty;

    public string Topic { get; set; } = string.Empty;

    public string GroupId { get; set; } = string.Empty;
}