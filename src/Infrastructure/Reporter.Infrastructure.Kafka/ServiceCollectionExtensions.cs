using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;

namespace Reporter.Infrastructure.Kafka;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddKafkaConsumer(this IServiceCollection services, IConfiguration configuration)
    {
        var settings = configuration.GetSection("Kafka:Consumer")
            .AsEnumerable()
            .ToDictionary(kv => kv.Key, kv => kv.Value);

        if (settings is null)
        {
            throw new InvalidOperationException("Kafka consumer settings are not configured.");
        }

        var config = new ConsumerConfig(settings);
        configuration.GetSection("Kafka:Consumer").Bind(settings);
        services.AddSingleton(settings);
        return services;
    }
}