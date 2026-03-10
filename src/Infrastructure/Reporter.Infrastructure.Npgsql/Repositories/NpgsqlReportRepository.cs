using Npgsql;
using Reporter.Application.Abstractions.Persistence.Queries;
using Reporter.Application.Abstractions.Persistence.Repositories;
using Reporter.Domain.Items;
using Reporter.Domain.Reports;
using Reporter.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Reporter.Infrastructure.Npgsql.Repositories;

internal class NpgsqlReportRepository : IReportRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public NpgsqlReportRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    public async Task<Report> AddAsync(Report report, CancellationToken cancellationToken)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync(cancellationToken);
        await using NpgsqlCommand command = connection.CreateCommand();

        command.CommandText = """
                                INSERT INTO reports (item_id, start_time, end_time, status, ratio, payments_amount)
                                VALUES (@item_id, @start_time, @end_time, @status, @ratio, @payments_amount)
                                RETURNING report_id;
                              """;

        command.Parameters.AddWithValue("@item_id", report.ItemId.Value);
        command.Parameters.AddWithValue("@start_time", report.StartTime);
        command.Parameters.AddWithValue("@end_time", report.EndTime);
        command.Parameters.AddWithValue("@status", report.Status.ToString());
        object ratio = report.Ratio is null ? DBNull.Value : report.Ratio.Value.Value;
        command.Parameters.AddWithValue("@ratio", ratio);
        object paymentsCount = report.PaymentsCount is null ? DBNull.Value : report.PaymentsCount.Value.Value;
        command.Parameters.AddWithValue("@payments_amount", paymentsCount);

        long id = (long)(await command.ExecuteScalarAsync(cancellationToken) ??
                         throw new InvalidOperationException("Failed to insert report"));

        return report with { ReportId = new ReportId(id) };
    }

    public async Task<IEnumerable<Report>> QueryAsync(ReportQuery query, CancellationToken cancellationToken)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync(cancellationToken);

        var whereConditions = new List<string>();
        var parameters = new List<NpgsqlParameter>();
        var commandTextBuilder = new StringBuilder("""
                                                   SELECT report_id, item_id, start_time, end_time, status, ratio, payments_amount
                                                   FROM reports 
                                                   """);

        if (query.ReportIds.Length > 0)
        {
            string placeholders = string.Join(", ", query.ReportIds.Select((_, i) => $"@report_id{i}"));
            whereConditions.Add($"report_id IN ({placeholders})");
            parameters.AddRange(query.ReportIds.Select((reportId, i) =>
                new NpgsqlParameter($"@report_id{i}", reportId.Value)));
        }

        if (query.ItemIds.Length > 0)
        {
            string placeholders = string.Join(", ", query.ItemIds.Select((_, i) => $"@item_id{i}"));
            whereConditions.Add($"item_id IN ({placeholders})");
            parameters.AddRange(query.ItemIds.Select((itemId, i) =>
                new NpgsqlParameter($"@item_id{i}", itemId.Value)));
        }

        if (query.StartDate is not null)
        {
            whereConditions.Add("start_time >= @start_date");
            parameters.Add(new NpgsqlParameter("@start_date", query.StartDate.Value));
        }

        if (query.EndDate is not null)
        {
            whereConditions.Add("end_time <= @end_date");
            parameters.Add(new NpgsqlParameter("@end_date", query.EndDate.Value));
        }

        if (query.Statuses.Length > 0)
        {
            string placeholders = string.Join(", ", query.Statuses.Select((_, i) => $"@status{i}"));
            whereConditions.Add($"status IN ({placeholders})");
            parameters.AddRange(query.Statuses.Select((status, i) =>
                new NpgsqlParameter($"@status{i}", status.ToString())));
        }

        if (whereConditions.Count > 0)
        {
            commandTextBuilder.Append(" WHERE ");
            commandTextBuilder.Append(string.Join(" AND ", whereConditions));
        }

        if (query.OrderByReportId is not null)
        {
            commandTextBuilder.Append(" ORDER BY report_id ");
            commandTextBuilder.Append(query.OrderByReportId == ReportQuery.Order.Ascending ? "ASC" : "DESC");
        }

        await using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = commandTextBuilder.ToString();
        command.Parameters.AddRange(parameters.ToArray());

        var reports = new List<Report>();
        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            reports.Add(MapReportFromReader(reader));
        }

        return reports;
    }

    public async Task UpdateAsync(Report report, CancellationToken cancellationToken)
    {
        await using NpgsqlConnection connection = await _dataSource.OpenConnectionAsync(cancellationToken);
        await using NpgsqlCommand command = connection.CreateCommand();

        command.CommandText = """
                              UPDATE reports
                              SET item_id = @item_id, start_time = @start_time, end_time = @end_time, status = @status, ratio = @ratio, payments_amount = @payments_amount
                              WHERE report_id = @report_id;
                              """;

        command.Parameters.AddWithValue("@report_id", report.ReportId.Value);
        command.Parameters.AddWithValue("@item_id", report.ItemId.Value);
        command.Parameters.AddWithValue("@start_time", report.StartTime);
        command.Parameters.AddWithValue("@end_time", report.EndTime);
        command.Parameters.AddWithValue("@status", report.Status.ToString());
        object ratio = report.Ratio is null ? DBNull.Value : report.Ratio.Value.Value;
        command.Parameters.AddWithValue("@ratio", ratio);
        object paymentsCount = report.PaymentsCount is null ? DBNull.Value : report.PaymentsCount.Value.Value;
        command.Parameters.AddWithValue("@payments_amount", paymentsCount);

        int rowsAffected = await command.ExecuteNonQueryAsync(cancellationToken);

        if (rowsAffected != 1)
        {
            throw new InvalidOperationException(
                "Validation error: report not found or multiple reports with the same report id");
        }
    }

    private Report MapReportFromReader(NpgsqlDataReader reader)
    {
        if (Enum.TryParse(reader.GetString(reader.GetOrdinal("status")), out ReportStatus status) is false)
        {
            throw new InvalidOperationException(
                $"Invalid report status: {reader.GetString(reader.GetOrdinal("status"))}");
        }

        Ratio? ratio = reader.IsDBNull(reader.GetOrdinal("ratio"))
            ? null
            : new Ratio(reader.GetDouble(reader.GetOrdinal("ratio")));

        PaymentsCount? paymentsCount = reader.IsDBNull(reader.GetOrdinal("payments_amount"))
            ? null
            : new PaymentsCount(reader.GetInt64(reader.GetOrdinal("payments_amount")));

        return new Report(
            new ReportId(reader.GetInt64(reader.GetOrdinal("report_id"))),
            new ItemId(reader.GetInt64(reader.GetOrdinal("item_id"))),
            reader.GetDateTime(reader.GetOrdinal("start_time")),
            reader.GetDateTime(reader.GetOrdinal("end_time")),
            status,
            ratio,
            paymentsCount);
    }
}