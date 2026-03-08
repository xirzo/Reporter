using Reporter.Application.Abstractions.Persistence.Queries;
using Reporter.Application.Domain.Reports;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Reporter.Application.Abstractions.Persistence.Repositories;

public interface IReportRepository
{
    Task<Report> AddAsync(Report report, CancellationToken cancellationToken);

    Task<IEnumerable<Report>> QueryAsync(ReportQuery query, CancellationToken cancellationToken);

    Task UpdateAsync(Report report, CancellationToken cancellationToken);
}