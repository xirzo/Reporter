using Npgsql;
using Reporter.Application.Abstractions.Persistence.Queries;
using Reporter.Application.Abstractions.Persistence.Repositories;
using Reporter.Domain.Registrations;
using Reporter.Domain.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Reporter.Infrastructure.Npgsql.Repositories;

public class NpgsqlRegistrationRepository : IRegistrationRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public NpgsqlRegistrationRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    public async Task<Registration> AddAsync(Registration registration, CancellationToken cancellationToken)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync(cancellationToken);
        await using NpgsqlCommand command = connection.CreateCommand();

        command.CommandText = """
                                INSERT INTO registrations (report_id)
                                VALUES (@report_id)
                                RETURNING registration_id;
                              """;

        command.Parameters.AddWithValue("@report_id", registration.ReportId.Value);

        long id = (long)(await command.ExecuteScalarAsync(cancellationToken) ??
                         throw new InvalidOperationException("Failed to insert registration"));

        return registration with { RegistrationId = new RegistrationId(id) };
    }

    public async Task<IEnumerable<Registration>> QueryAsync(
        RegistrationQuery query,
        CancellationToken cancellationToken)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync(cancellationToken);

        var whereConditions = new List<string>();
        var parameters = new List<NpgsqlParameter>();
        var commandTextBuilder = new StringBuilder("""
                                                   SELECT registration_id, report_id
                                                   FROM registrations
                                                   """);

        if (query.RegistrationIds.Length > 0)
        {
            string placeholders = string.Join(", ", query.RegistrationIds.Select((_, i) => $"@registration_id{i}"));
            whereConditions.Add($"registration_id IN ({placeholders})");
            parameters.AddRange(query.RegistrationIds.Select((itemId, i) =>
                new NpgsqlParameter($"@registration_id{i}", itemId.Value)));
        }

        if (whereConditions.Count > 0)
        {
            commandTextBuilder.Append(" WHERE ");
            commandTextBuilder.Append(string.Join(" AND ", whereConditions));
        }

        await using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = commandTextBuilder.ToString();
        command.Parameters.AddRange(parameters.ToArray());

        var registrations = new List<Registration>();
        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            registrations.Add(MapRegistrationFromReader(reader));
        }

        return registrations;
    }

    private Registration MapRegistrationFromReader(NpgsqlDataReader reader)
    {
        return new Registration(
            new RegistrationId(reader.GetInt64(reader.GetOrdinal("registration_id"))),
            new ReportId(reader.GetInt64(reader.GetOrdinal("report_id"))));
    }
}