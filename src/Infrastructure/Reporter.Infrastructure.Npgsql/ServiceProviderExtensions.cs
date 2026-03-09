using FluentMigrator.Runner;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace Reporter.Infrastructure.Npgsql;

public static class ServiceProviderExtensions
{
    public static IServiceProvider MigrateUp(this IServiceProvider services)
    {
        IMigrationRunner runner = services.GetRequiredService<IMigrationRunner>();
        runner.MigrateUp();
        return services;
    }
}