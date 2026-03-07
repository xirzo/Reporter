using Reporter.Application.Contracts.Reports.Operations;
using System.Threading;
using System.Threading.Tasks;

namespace Reporter.Application.Contracts.Reports;

public interface IReportService
{
    Task<CreateReport.Response> CreateReportAsync(CreateReport.Request request, CancellationToken cancellationToken);
}