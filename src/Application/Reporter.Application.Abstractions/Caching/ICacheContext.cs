using Reporter.Application.Abstractions.Caching.Repositories;

namespace Reporter.Application.Abstractions.Caching;

public interface ICacheContext
{
    ICacheRegistrationRepository RegistrationRepository { get; }

    ICacheReportRepository ReportRepository { get; }
}