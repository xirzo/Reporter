using Reporter.Application.Abstractions.Persistence.Repositories;

namespace Reporter.Application.Abstractions.Persistence;

public interface IPersistenceContext
{
    IReportRepository ReportRepository { get; }
}