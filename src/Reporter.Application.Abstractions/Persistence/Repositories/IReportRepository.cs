using Reporter.Application.Domain.Reports;
using System.Threading;
using System.Threading.Tasks;

namespace Reporter.Application.Abstractions.Persistence.Repositories;

public interface IReportRepository
{
    Task<Report> AddAsync(Report report, CancellationToken cancellationToken);
}