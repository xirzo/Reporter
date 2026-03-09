using Reporter.Application.Abstractions.Persistence.Repositories;

namespace Reporter.Application.Abstractions.Persistence;

public interface IPersistenceContext
{
    IActionRepository ActionRepository { get; }

    IRegistrationRepository RegistrationRepository { get; }

    IReportRepository ReportRepository { get; }
}