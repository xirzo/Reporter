using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Reporter.Infrastructure.Processer.Services;
using Reporter.Infrastructure.Processer.Settings;

namespace Reporter.Infrastructure.Processer;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddProcesser(this IServiceCollection services, IConfiguration configuration)
    {
        var settings = new ReportProcesserSettings();
        configuration.GetSection("Services:ReportProcesser").Bind(settings);
        services.AddSingleton(settings);
        services.AddHostedService<ReportProcesserService>();
        return services;
    }
}