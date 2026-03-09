using Reporter.Application.Abstractions.Persistence;
using Reporter.Application.Abstractions.Persistence.Repositories;

namespace Reporter.Infrastructure.Npgsql;

internal class NpgsqlPersistenceContext : IPersistenceContext
{
    public NpgsqlPersistenceContext(
        IActionRepository actionRepository,
        IRegistrationRepository registrationRepository,
        IReportRepository reportRepository)
    {
        ActionRepository = actionRepository;
        RegistrationRepository = registrationRepository;
        ReportRepository = reportRepository;
    }

    public IActionRepository ActionRepository { get; }

    public IRegistrationRepository RegistrationRepository { get; }

    public IReportRepository ReportRepository { get; }
}