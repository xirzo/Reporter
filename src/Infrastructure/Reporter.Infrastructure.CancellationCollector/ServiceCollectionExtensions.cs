using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Reporter.Infrastructure.CancellationCollector.Services;
using Reporter.Infrastructure.CancellationCollector.Settings;

namespace Reporter.Infrastructure.CancellationCollector;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCancellationCollector(this IServiceCollection services, IConfiguration configuration)
    {
        var settings = new CancellationCollectorSettings();
        configuration.GetSection("Services:CancellationCollector").Bind(settings);
        services.AddSingleton(settings);
        services.AddHostedService<CancellationCollectorService>();
        return services;
    }
}