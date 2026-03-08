using Microsoft.Extensions.DependencyInjection;
using Reporter.Presentation.Grpc.Services;

namespace Reporter.Presentation.Grpc;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddGrpc(this IServiceCollection services)
    {
        services.AddSingleton<ReportController>();
        return services;
    }
}