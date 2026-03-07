using Reporter.Application.Abstractions.Persistence;
using Reporter.Application.Contracts.Reports;
using Reporter.Application.Contracts.Reports.Operations;
using System.Threading;
using System.Threading.Tasks;

namespace Reporter.Application.Services;

internal class ReportService : IReportService
{
    private readonly IPersistenceContext _persistenceContext;

    public ReportService(IPersistenceContext persistenceContext)
    {
        _persistenceContext = persistenceContext;
    }

    public Task<CreateReport.Response> CreateReportAsync(
        CreateReport.Request request,
        CancellationToken cancellationToken)
    {
        throw new System.NotImplementedException();
    }
}