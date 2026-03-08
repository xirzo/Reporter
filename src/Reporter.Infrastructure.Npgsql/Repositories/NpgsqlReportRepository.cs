using Npgsql;
using Reporter.Application.Abstractions.Persistence.Queries;
using Reporter.Application.Abstractions.Persistence.Repositories;
using Reporter.Application.Domain.Reports;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Reporter.Infrastructure.Npgsql.Repositories;

public class NpgsqlReportRepository : IReportRepository
{
    private readonly NpgsqlConnection _connection;

    public NpgsqlReportRepository(NpgsqlConnection connection)
    {
        _connection = connection;
    }

    public async Task<Report> AddAsync(Report report, CancellationToken cancellationToken)
    {
        try
        {
            await _connection.OpenAsync(cancellationToken);
            await using NpgsqlCommand command = _connection.CreateCommand();

            command.CommandText = """
                                    INSERT INTO reports (registration_id, item_id, start_time, end_time, status, ratio, payments_amount)
                                    VALUES (@registration_id, @item_id, @start_time, @end_time, @status, @ratio, @payments_amount)
                                    RETURNING id;
                                  """;

            command.Parameters.AddWithValue("@registration_id", report.RegistrationId);
            command.Parameters.AddWithValue("@item_id", report.ItemId);
            command.Parameters.AddWithValue("@start_time", report.StartTime);
            command.Parameters.AddWithValue("@end_time", report.EndTime);
            command.Parameters.AddWithValue("@status", report.Status);
            object ratio = report.Ratio is null
                ? DBNull.Value
                : report.Ratio.Value;
            command.Parameters.AddWithValue("@ratio", ratio);
            object paymentsCount = report.PaymentsCount is null
                ? DBNull.Value
                : report.PaymentsCount.Value;
            command.Parameters.AddWithValue("@payments_count", paymentsCount);

            long id = (long)(await command.ExecuteScalarAsync(cancellationToken) ??
                             throw new InvalidOperationException("Failed to insert report"));

            return report with { RegistrationId = new RegistrationId(id) };
        }
        finally
        {
            await _connection.CloseAsync();
        }
    }

    public Task<IEnumerable<Report>> QueryAsync(ReportQuery query, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(Report report, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}