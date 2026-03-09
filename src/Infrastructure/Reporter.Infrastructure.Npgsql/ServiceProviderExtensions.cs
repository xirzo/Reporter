using FluentMigrator.Runner;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace Reporter.Infrastructure.Npgsql;

public static class ServiceProviderExtensions
{
    public static IServiceProvider MigrateUp(this IServiceProvider services)
    {
        using IServiceScope scope = services.CreateScope();
        IMigrationRunner runner = scope.ServiceProvider.GetRequiredService<IMigrationRunner>();
        runner.MigrateUp();
        return services;
    }
}