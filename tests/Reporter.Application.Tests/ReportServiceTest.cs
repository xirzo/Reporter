using Reporter.Application.Abstractions.Caching;
using Reporter.Application.Abstractions.Persistence;
using Reporter.Application.Abstractions.Persistence.Queries;
using Reporter.Application.Contracts.Reports.Operations;
using Reporter.Application.Services;
using Reporter.Domain.Actions;
using Reporter.Domain.Items;
using Reporter.Domain.Registrations;
using Reporter.Domain.Reports;
using Action = Reporter.Domain.Actions.Action;

namespace Reporter.Application.Tests;

public class ReportServiceTest
{
    [Fact]
    public async Task CreateReportAsync_StartTimeFurtherThanEndTime_ReturnsInvalidTimeRange()
    {
        // Arrange
        IPersistenceContext persistenceContext = Substitute.For<IPersistenceContext>();
        ICacheContext cacheContext = Substitute.For<ICacheContext>();
        var reportService = new ReportService(persistenceContext, cacheContext);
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
            new ReportId(0),
            new ItemId(1),
            DateTime.UtcNow.AddHours(-2),
            DateTime.UtcNow.AddHours(-1),
            ReportStatus.Processing,
            null,
            null);

        IPersistenceContext persistenceContext = Substitute.For<IPersistenceContext>();
        ICacheContext cacheContext = Substitute.For<ICacheContext>();
        cacheContext.ReportRepository.FindAsync(Arg.Any<ReportId>(), Arg.Any<CancellationToken>())
            .Returns(cachedReport);
        cacheContext.RegistrationRepository.FindAsync(Arg.Any<RegistrationId>(), Arg.Any<CancellationToken>())
            .Returns(new Registration(new RegistrationId(0), new ReportId(0)));
        var reportService = new ReportService(persistenceContext, cacheContext);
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
            new ReportId(0),
            new ItemId(1),
            DateTime.UtcNow.AddHours(-2),
            DateTime.UtcNow.AddHours(-1),
            ReportStatus.Processing,
            null,
            null);

        IPersistenceContext persistenceContext = Substitute.For<IPersistenceContext>();
        persistenceContext.ReportRepository.QueryAsync(Arg.Any<ReportQuery>(), Arg.Any<CancellationToken>())
            .Returns([persistenceReport]);
        ICacheContext cacheContext = Substitute.For<ICacheContext>();
        var reportService = new ReportService(persistenceContext, cacheContext);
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
            new ReportId(0),
            new ItemId(0),
            DateTime.UtcNow.AddHours(-2),
            DateTime.UtcNow.AddHours(-1),
            ReportStatus.Processing,
            null,
            null);

        IPersistenceContext persistenceContext = Substitute.For<IPersistenceContext>();
        ICacheContext cacheContext = Substitute.For<ICacheContext>();
        persistenceContext.ReportRepository.AddAsync(Arg.Any<Report>(), Arg.Any<CancellationToken>())
            .Returns(persistenceReport);
        persistenceContext.RegistrationRepository.AddAsync(Arg.Any<Registration>(), Arg.Any<CancellationToken>())
            .Returns(new Registration(new RegistrationId(0), new ReportId(0)));
        var reportService = new ReportService(persistenceContext, cacheContext);
        var request = new CreateReport.Request(0, 0, DateTime.UtcNow.AddHours(-2), DateTime.UtcNow.AddHours(-1));

        // Act
        CreateReport.Response response = await reportService.CreateReportAsync(request, CancellationToken.None);

        // Assert
        var success = response as CreateReport.Response.Success;
        Assert.NotNull(success);
        Assert.Equal(persistenceReport.ItemId.Value, success.Report.ItemId);
    }

    [Fact]
    public async Task CalculateReportAsync_NoReportExists_ReturnsNotFound()
    {
        // Arrange
        IPersistenceContext persistenceContext = Substitute.For<IPersistenceContext>();
        ICacheContext cacheContext = Substitute.For<ICacheContext>();
        var reportService = new ReportService(persistenceContext, cacheContext);
        var request = new CalculateReport.Request(0);

        // Act
        CalculateReport.Response response = await reportService.CalculateReportAsync(request, CancellationToken.None);

        // Assert
        Assert.NotNull(response as CalculateReport.Response.ReportNotFound);
    }

    [Fact]
    public async Task CalculateReportAsync_ReportExists_ReturnsDoneReport()
    {
        // Arrange
        var persistenceReport = new Report(
            new ReportId(0),
            new ItemId(0),
            DateTime.UtcNow.AddHours(-25),
            DateTime.UtcNow.AddHours(-1),
            ReportStatus.Processing,
            null,
            null);

        var actions = new List<Action>
        {
            new(new ActionId(0), new ItemId(0), ActionType.Payment, DateTime.UtcNow.AddHours(-2)),
            new(new ActionId(1), new ItemId(0), ActionType.Payment, DateTime.UtcNow.AddHours(-3)),
            new(new ActionId(2), new ItemId(0), ActionType.Payment, DateTime.UtcNow.AddHours(-4)),
            new(new ActionId(3), new ItemId(0), ActionType.View, DateTime.UtcNow.AddHours(-4)),
            new(new ActionId(4), new ItemId(0), ActionType.View, DateTime.UtcNow.AddHours(-5)),
        };

        IPersistenceContext persistenceContext = Substitute.For<IPersistenceContext>();
        persistenceContext.ReportRepository.QueryAsync(Arg.Any<ReportQuery>(), Arg.Any<CancellationToken>())
            .Returns([persistenceReport]);
        persistenceContext.ActionRepository.QueryAsync(Arg.Any<ActionQuery>(), Arg.Any<CancellationToken>())
            .Returns(actions);
        ICacheContext cacheContext = Substitute.For<ICacheContext>();
        var reportService = new ReportService(persistenceContext, cacheContext);
        var request = new CalculateReport.Request(0);

        // Act
        CalculateReport.Response response = await reportService.CalculateReportAsync(request, CancellationToken.None);

        // Assert
        var success = response as CalculateReport.Response.Success;
        Assert.NotNull(success);
        Assert.NotNull(success.Report.Ratio);
        Assert.Equal("Done", success.Report.Status);
        Assert.InRange(success.Report.Ratio.Value, 0.6, 0.7);
    }
}