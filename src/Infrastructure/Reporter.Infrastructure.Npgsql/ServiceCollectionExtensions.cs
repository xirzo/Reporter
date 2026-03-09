using FluentMigrator.Runner;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Reporter.Application.Abstractions.Persistence;
using Reporter.Application.Abstractions.Persistence.Repositories;
using Reporter.Infrastructure.Npgsql.Repositories;
using System;

namespace Reporter.Infrastructure.Npgsql;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddNpgsql(this IServiceCollection services, IConfiguration configuration)
    {
        string? connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrEmpty(connectionString))
        {
            throw new ArgumentNullException(
                nameof(connectionString),
                "Provide database connection string in configuration.");
        }

        services.AddTransient<NpgsqlConnection>(_ => new NpgsqlConnection(connectionString));

        services.AddTransient<IActionRepository, NpgsqlActionRepository>();
        services.AddTransient<IRegistrationRepository, NpgsqlRegistrationRepository>();
        services.AddTransient<IReportRepository, NpgsqlReportRepository>();
        services.AddTransient<IPersistenceContext, NpgsqlPersistenceContext>();

        services.AddFluentMigratorCore()
            .ConfigureRunner(rb => rb
                .AddPostgres()
                .WithGlobalConnectionString(connectionString)
                .ScanIn(typeof(ServiceCollectionExtensions).Assembly)
                .For.Migrations());

        return services;
    }
}