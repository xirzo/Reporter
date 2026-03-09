using Reporter.Domain.Reports;
using System.Threading;
using System.Threading.Tasks;

namespace Reporter.Application.Abstractions.Caching.Repositories;

public interface ICacheReportRepository
{
    Task SetAsync(Report report, CancellationToken cancellationToken);

    Task<Report?> FindAsync(ReportId reportId, CancellationToken cancellationToken);
}