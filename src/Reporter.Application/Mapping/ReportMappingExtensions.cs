using Reporter.Application.Contracts.Reports.Dtos;
using Reporter.Application.Domain.Reports;

namespace Reporter.Application.Mapping;

public static class ReportMappingExtensions
{
    public static ReportDto MapToDto(this Report report)
    {
        return new ReportDto(
            report.RegistrationId.Value,
            report.ItemId.Value,
            report.StartTime,
            report.EndTime,
            report.Status.ToString(),
            report.Ratio?.Value,
            report.PaymentsAmount?.Value);
    }
}