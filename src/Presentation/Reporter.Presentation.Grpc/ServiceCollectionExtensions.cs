using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Reporter.Presentation.Grpc.Services;
using System;
using System.Threading.RateLimiting;

namespace Reporter.Presentation.Grpc;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddGrpcApi(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddGrpc();

        int permitLimit = int.Parse(
            configuration["Api:RateLimiting:PermitLimit"] ?? throw new ArgumentNullException(nameof(permitLimit)));
        TimeSpan window = TimeSpan.Parse(
            configuration["Api:RateLimiting:Window"] ?? throw new ArgumentNullException(nameof(window)));

        services.AddRateLimiter(options =>
        {
            options.AddFixedWindowLimiter(
                "ReportServiceLimiter",
                limiterOptions =>
                {
                    limiterOptions.PermitLimit = permitLimit;
                    limiterOptions.Window = window;
                    limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                    limiterOptions.QueueLimit = 0;
                });
        });

        return services;
    }

    public static WebApplication MapGrpc(this WebApplication app)
    {
        app.MapGrpcService<ReportService>();
        return app;
    }
}