using Reporter.Application.Domain;
using System.Threading.Tasks;

namespace Reporter.Application.Abstractions.Persistence.Repositories;

public interface IReportRepository
{
    Task<Report> Add(Report report);
}