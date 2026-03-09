using Confluent.Kafka;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Reporter.Application.Contracts.Reports;
using Reporter.Application.Contracts.Reports.Operations;
using Reporter.Infrastructure.Kafka.Settings;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Reporter.Infrastructure.Kafka.Services;

internal class KafkaConsumerService : BackgroundService
{
    private readonly IReportService _reportService;
    private readonly KafkaConsumerSettings _settings;
    private readonly ILogger<KafkaConsumerService> _logger;
    private readonly IConsumer<Ignore, string> _consumer;

    public KafkaConsumerService(
        IReportService reportService,
        KafkaConsumerSettings settings,
        ILogger<KafkaConsumerService> logger)
    {
        _reportService = reportService;
        _settings = settings;
        _logger = logger;

        var config = new ConsumerConfig
        {
            BootstrapServers = _settings.BootstrapServers,
            GroupId = _settings.GroupId,
            AutoOffsetReset = AutoOffsetReset.Earliest,
        };

        _consumer = new ConsumerBuilder<Ignore, string>(config).Build();
    }

    public override void Dispose()
    {
        _consumer.Dispose();
        base.Dispose();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _consumer.Subscribe(_settings.Topic);
        _logger.LogInformation("Kafka consumer started and subscribed to topic {Topic}", _settings.Topic);

        while (stoppingToken.IsCancellationRequested is false)
        {
            try
            {
                ConsumeResult<Ignore, string> consumeResult = _consumer.Consume(stoppingToken);

                _logger.LogInformation(
                    $"Consumed message from topic {consumeResult.Topic}: {consumeResult.Message.Value}");

                CreateReport.Request? request =
                    JsonSerializer.Deserialize<CreateReport.Request>(consumeResult.Message.Value);

                if (request is null)
                {
                    _logger.LogError("Failed to deserialize message from Kafka");
                    continue;
                }

                await _reportService.CreateReportAsync(request, stoppingToken);
            }
            catch (KafkaException e)
            {
                _logger.LogError($"Commit error: {e.Error.Reason}");
            }
        }

        _consumer.Close();
        _logger.LogInformation("Kafka consumer stopped");
    }
}