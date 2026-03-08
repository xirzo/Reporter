using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Reporter.Infrastructure.Kafka.Services;
using Reporter.Infrastructure.Kafka.Settings;

namespace Reporter.Infrastructure.Kafka;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddKafkaConsumer(this IServiceCollection services, IConfiguration configuration)
    {
        var settings = new KafkaConsumerSettings();
        configuration.GetSection("Kafka:Consumer").Bind(settings);
        services.AddSingleton(settings);
        services.AddHostedService<KafkaConsumerService>();
        return services;
    }
}