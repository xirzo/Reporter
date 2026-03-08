using Microsoft.Extensions.DependencyInjection;

namespace Reporter.Presentation.Rest;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRest(this IServiceCollection services)
    {
        services.AddControllers();
        return services;
    }
}