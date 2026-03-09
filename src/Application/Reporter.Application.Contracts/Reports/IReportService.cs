using Reporter.Application.Contracts.Reports.Dtos;
using Reporter.Application.Contracts.Reports.Operations;
using Reporter.Application.Contracts.Reports.Queries;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Reporter.Application.Contracts.Reports;

public interface IReportService
{
    Task<CreateReport.Response> CreateReportAsync(CreateReport.Request request, CancellationToken cancellationToken);

    Task<CalculateReport.Response> CalculateReportAsync(
        CalculateReport.Request request,
        CancellationToken cancellationToken);

    Task<CancelReport.Response> CancelReportAsync(CancelReport.Request request, CancellationToken cancellationToken);

    Task<IEnumerable<ReportDto>> QueryAsync(ReportDtoQuery query, CancellationToken cancellationToken);
}