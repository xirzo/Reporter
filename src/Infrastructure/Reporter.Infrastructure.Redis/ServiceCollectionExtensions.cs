using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Reporter.Application.Abstractions.Caching;
using Reporter.Application.Abstractions.Caching.Repositories;
using Reporter.Infrastructure.Redis.Repositories;

namespace Reporter.Infrastructure.Redis;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddRedis(IConfiguration configuration)
        {
            services.AddTransient<ICacheRegistrationRepository, RedisCacheRegistrationRepository>();
            services.AddTransient<ICacheReportRepository, RedisCacheReportRepository>();
            services.AddTransient<ICacheContext, RedisCacheContext>();

            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = configuration.GetConnectionString("Redis");
            });

            return services;
        }
    }
}