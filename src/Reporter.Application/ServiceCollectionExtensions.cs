using Microsoft.Extensions.DependencyInjection;
using Reporter.Application.Contracts.Actions;
using Reporter.Application.Contracts.Reports;
using Reporter.Application.Services;

namespace Reporter.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<IActionService, ActionService>();
        services.AddSingleton<IReportService, ReportService>();
        return services;
    }
}