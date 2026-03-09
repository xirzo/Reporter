using Reporter.Application.Abstractions.Persistence;
using Reporter.Application.Abstractions.Persistence.Repositories;

namespace Reporter.Infrastructure.Npgsql;

internal class NpgsqlPersistenceContext : IPersistenceContext
{
    public NpgsqlPersistenceContext(IActionRepository actionRepository, IReportRepository reportRepository)
    {
        ActionRepository = actionRepository;
        ReportRepository = reportRepository;
    }

    public IActionRepository ActionRepository { get; }

    public IReportRepository ReportRepository { get; }
}