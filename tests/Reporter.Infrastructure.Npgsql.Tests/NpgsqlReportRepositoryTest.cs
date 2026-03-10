using Npgsql;
using Reporter.Application.Abstractions.Persistence.Queries;
using Reporter.Domain.Items;
using Reporter.Domain.Reports;
using Reporter.Domain.ValueObjects;
using Reporter.Infrastructure.Npgsql.Repositories;

namespace Reporter.Infrastructure.Npgsql.Tests;

public class NpgsqlReportRepositoryTest : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgresqlContainer = new PostgreSqlBuilder("postgres:18.3-alpine")
        .Build();

    [Fact]
    public async Task AddAsync_ValidReport_ReturnsReport()
    {
        // Arrange
        await using var dataSource = NpgsqlDataSource.Create(_postgresqlContainer.GetConnectionString());
        var repository = new NpgsqlReportRepository(dataSource);

        var report = new Report(
            ReportId.Default,
            new ItemId(1),
            DateTime.UtcNow.AddHours(-1),
            DateTime.UtcNow,
            ReportStatus.Processing,
            null,
            null);

        // Act
        Report addedReport = await repository.AddAsync(report, CancellationToken.None);

        // Assert
        Assert.NotEqual(ReportId.Default, addedReport.ReportId);
        Assert.Equal(report.ItemId, addedReport.ItemId);
        Assert.Equal(report.StartTime, addedReport.StartTime, TimeSpan.FromMilliseconds(1));
        Assert.Equal(report.EndTime, addedReport.EndTime, TimeSpan.FromMilliseconds(1));
        Assert.Equal(report.Status, addedReport.Status);
        Assert.Null(addedReport.Ratio);
        Assert.Null(addedReport.PaymentsCount);
    }

    [Fact]
    public async Task AddAsync_ReportWithOptionalFields_ReturnsReportWithOptionalFields()
    {
        // Arrange
        await using var dataSource = NpgsqlDataSource.Create(_postgresqlContainer.GetConnectionString());
        var repository = new NpgsqlReportRepository(dataSource);

        var report = new Report(
            ReportId.Default,
            new ItemId(2),
            DateTime.UtcNow.AddHours(-2),
            DateTime.UtcNow,
            ReportStatus.Done,
            new Ratio(0.75),
            new PaymentsCount(10));

        // Act
        Report addedReport = await repository.AddAsync(report, CancellationToken.None);

        // Assert
        Assert.NotEqual(ReportId.Default, addedReport.ReportId);
        Assert.Equal(report.Status, addedReport.Status);
        Assert.NotNull(addedReport.Ratio);
        Assert.Equal(report.Ratio!.Value.Value, addedReport.Ratio!.Value.Value);
        Assert.NotNull(addedReport.PaymentsCount);
        Assert.Equal(report.PaymentsCount!.Value.Value, addedReport.PaymentsCount!.Value.Value);
    }

    [Fact]
    public async Task QueryAsync_ByItemId_ReturnsSameReport()
    {
        // Arrange
        await using var dataSource = NpgsqlDataSource.Create(_postgresqlContainer.GetConnectionString());
        var repository = new NpgsqlReportRepository(dataSource);

        var report = new Report(
            ReportId.Default,
            new ItemId(0),
            DateTime.UtcNow.AddHours(-1),
            DateTime.UtcNow,
            ReportStatus.Processing,
            null,
            null);

        Report addedReport = await repository.AddAsync(report, CancellationToken.None);

        var query = ReportQuery.Build(builder => builder.WithItemId(report.ItemId));

        // Act
        IEnumerable<Report> resultsEnum = await repository.QueryAsync(query, CancellationToken.None);

        // Assert
        var results = resultsEnum.ToList();
        Assert.Single(results);
        Report queried = results.First();
        Assert.Equal(addedReport.ReportId, queried.ReportId);
        Assert.Equal(addedReport.ItemId, queried.ItemId);
        Assert.Equal(addedReport.Status, queried.Status);
        Assert.Equal(addedReport.StartTime, queried.StartTime, TimeSpan.FromMilliseconds(1));
        Assert.Equal(addedReport.EndTime, queried.EndTime, TimeSpan.FromMilliseconds(1));
    }

    [Fact]
    public async Task QueryAsync_ByStatus_ReturnsOnlyMatchingReports()
    {
        // Arrange
        await using var dataSource = NpgsqlDataSource.Create(_postgresqlContainer.GetConnectionString());
        var repository = new NpgsqlReportRepository(dataSource);

        await repository.AddAsync(
            new Report(
                ReportId.Default,
                new ItemId(1),
                DateTime.UtcNow.AddHours(-2),
                DateTime.UtcNow,
                ReportStatus.Processing,
                null,
                null),
            CancellationToken.None);

        await repository.AddAsync(
            new Report(
                ReportId.Default,
                new ItemId(2),
                DateTime.UtcNow.AddHours(-2),
                DateTime.UtcNow,
                ReportStatus.Done,
                null,
                null),
            CancellationToken.None);

        var query = ReportQuery.Build(builder
            => builder.WithStatus(ReportStatus.Done));

        // Act
        IEnumerable<Report> resultsEnum = await repository.QueryAsync(query, CancellationToken.None);

        // Assert
        var results = resultsEnum.ToList();
        Assert.Single(results);
        Assert.Equal(ReportStatus.Done, results.First().Status);
    }

    [Fact]
    public async Task UpdateAsync_ExistingReport_PersistsChanges()
    {
        // Arrange
        await using var dataSource = NpgsqlDataSource.Create(_postgresqlContainer.GetConnectionString());
        var repository = new NpgsqlReportRepository(dataSource);

        var report = new Report(
            ReportId.Default,
            new ItemId(1),
            DateTime.UtcNow.AddHours(-1),
            DateTime.UtcNow,
            ReportStatus.Processing,
            null,
            null);

        Report addedReport = await repository.AddAsync(report, CancellationToken.None);
        addedReport.Calculate(1, 2);

        // Act
        await repository.UpdateAsync(addedReport, CancellationToken.None);

        // Assert
        var query = ReportQuery.Build(builder => builder.WithReportId(addedReport.ReportId));
        var results = (await repository.QueryAsync(query, CancellationToken.None)).ToList();
        Assert.Single(results);
        Report queried = results.First();
        Assert.Equal(ReportStatus.Done, queried.Status);
        Assert.NotNull(queried.Ratio);
        Assert.Equal(0.5, queried.Ratio!.Value.Value, 0.0001);
        Assert.NotNull(queried.PaymentsCount);
        Assert.Equal(2, queried.PaymentsCount!.Value.Value);
    }

    public async Task InitializeAsync()
    {
        await _postgresqlContainer.StartAsync();
        await CreateSchemaAsync();
    }

    public Task DisposeAsync()
    {
        return _postgresqlContainer.DisposeAsync()
            .AsTask();
    }

    private async Task CreateSchemaAsync()
    {
        await using var connection = new NpgsqlConnection(_postgresqlContainer.GetConnectionString());
        await connection.OpenAsync();

        await using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = """
                              CREATE TABLE reports (
                                  report_id BIGINT GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                                  item_id BIGINT NOT NULL,
                                  start_time TIMESTAMP NOT NULL,
                                  end_time TIMESTAMP NOT NULL,
                                  status VARCHAR(50) NOT NULL,
                                  ratio DOUBLE PRECISION NULL,
                                  payments_amount BIGINT NULL
                              );
                              """;
        await command.ExecuteNonQueryAsync();
    }
}