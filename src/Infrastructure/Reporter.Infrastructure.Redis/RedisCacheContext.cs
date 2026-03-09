using Reporter.Application.Abstractions.Caching;
using Reporter.Application.Abstractions.Caching.Repositories;

namespace Reporter.Infrastructure.Redis;

public class RedisCacheContext : ICacheContext
{
    public RedisCacheContext(
        ICacheRegistrationRepository registrationRepository,
        ICacheReportRepository reportRepository)
    {
        RegistrationRepository = registrationRepository;
        ReportRepository = reportRepository;
    }

    public ICacheRegistrationRepository RegistrationRepository { get; }

    public ICacheReportRepository ReportRepository { get; }
}