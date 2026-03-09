using Reporter.Application.Abstractions.Caching.Repositories;
using Reporter.Application.Abstractions.Persistence;
using Reporter.Application.Abstractions.Persistence.Queries;
using Reporter.Application.Contracts.Reports.Operations;
using Reporter.Application.Domain.Items;
using Reporter.Application.Domain.Reports;
using Reporter.Application.Services;

namespace Reporter.Application.Tests;

public class ReportServiceTest
{
    [Fact]
    public async Task CreateReportAsync_StartTimeFurtherThanEndTime_ReturnsInvalidTimeRange()
    {
        // Arrange
        IPersistenceContext persistenceContext = Substitute.For<IPersistenceContext>();
        ICacheReportRepository cacheReportRepository = Substitute.For<ICacheReportRepository>();
        var reportService = new ReportService(persistenceContext, cacheReportRepository);
        var request = new CreateReport.Request(0, 0, DateTime.UtcNow, DateTime.UtcNow.AddHours(-1));

        // Act
        CreateReport.Response response = await reportService.CreateReportAsync(request, CancellationToken.None);

        // Assert
        Assert.NotNull(response as CreateReport.Response.InvalidTimeRange);
    }

    [Fact]
    public async Task CreateReportAsync_CachedReportExists_ReturnsCachedReport()
    {
        // Arrange
        var cachedReport = new Report(
            new RegistrationId(0),
            new ItemId(1),
            DateTime.UtcNow.AddHours(-2),
            DateTime.UtcNow.AddHours(-1),
            ReportStatus.Processing,
            null,
            null);

        IPersistenceContext persistenceContext = Substitute.For<IPersistenceContext>();
        ICacheReportRepository cacheReportRepository = Substitute.For<ICacheReportRepository>();
        cacheReportRepository.FindAsync(Arg.Any<RegistrationId>(), Arg.Any<CancellationToken>())
            .Returns(cachedReport);
        var reportService = new ReportService(persistenceContext, cacheReportRepository);
        var request = new CreateReport.Request(0, 0, DateTime.UtcNow.AddHours(-2), DateTime.UtcNow.AddHours(-1));

        // Act
        CreateReport.Response response = await reportService.CreateReportAsync(request, CancellationToken.None);

        // Assert
        var success = response as CreateReport.Response.Success;
        Assert.NotNull(success);
        Assert.Equal(cachedReport.ItemId.Value, success.Report.ItemId);
    }

    [Fact]
    public async Task CreateReportAsync_ReportExists_ReturnsExistingReport()
    {
        // Arrange
        var persistenceReport = new Report(
            new RegistrationId(0),
            new ItemId(1),
            DateTime.UtcNow.AddHours(-2),
            DateTime.UtcNow.AddHours(-1),
            ReportStatus.Processing,
            null,
            null);

        IPersistenceContext persistenceContext = Substitute.For<IPersistenceContext>();
        persistenceContext.ReportRepository.QueryAsync(Arg.Any<ReportQuery>(), Arg.Any<CancellationToken>())
            .Returns([persistenceReport]);
        ICacheReportRepository cacheReportRepository = Substitute.For<ICacheReportRepository>();
        var reportService = new ReportService(persistenceContext, cacheReportRepository);
        var request = new CreateReport.Request(0, 0, DateTime.UtcNow.AddHours(-2), DateTime.UtcNow.AddHours(-1));

        // Act
        CreateReport.Response response = await reportService.CreateReportAsync(request, CancellationToken.None);

        // Assert
        var success = response as CreateReport.Response.Success;
        Assert.NotNull(success);
        Assert.Equal(persistenceReport.ItemId.Value, success.Report.ItemId);
    }

    [Fact]
    public async Task CreateReportAsync_NoReportExists_ReturnsNewReport()
    {
        // Arrange
        var persistenceReport = new Report(
            new RegistrationId(0),
            new ItemId(0),
            DateTime.UtcNow.AddHours(-2),
            DateTime.UtcNow.AddHours(-1),
            ReportStatus.Processing,
            null,
            null);

        IPersistenceContext persistenceContext = Substitute.For<IPersistenceContext>();
        ICacheReportRepository cacheReportRepository = Substitute.For<ICacheReportRepository>();
        persistenceContext.ReportRepository.AddAsync(Arg.Any<Report>(), Arg.Any<CancellationToken>())
            .Returns(persistenceReport);
        var reportService = new ReportService(persistenceContext, cacheReportRepository);
        var request = new CreateReport.Request(0, 0, DateTime.UtcNow.AddHours(-2), DateTime.UtcNow.AddHours(-1));

        // Act
        CreateReport.Response response = await reportService.CreateReportAsync(request, CancellationToken.None);

        // Assert
        var success = response as CreateReport.Response.Success;
        Assert.NotNull(success);
        Assert.Equal(persistenceReport.RegistrationId.Value, success.Report.RegistrationId);
    }
}