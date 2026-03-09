using Grpc.Core;
using Microsoft.AspNetCore.RateLimiting;
using Reporter.Application.Contracts.Reports;
using Reporter.Application.Contracts.Reports.Dtos;
using Reporter.Application.Contracts.Reports.Queries;
using Reporter.Presentation.Grpc.Protos;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Reporter.Presentation.Grpc.Services;

[EnableRateLimiting("ReportServiceLimiter")]
internal class ReportService : Protos.ReportService.ReportServiceBase
{
    private readonly IReportService _reportService;

    public ReportService(IReportService reportService)
    {
        _reportService = reportService;
    }

    public override async Task<GetReportResponse> GetReport(GetReportRequest request, ServerCallContext context)
    {
        ReportDto? report = (await _reportService.QueryAsync(
            ReportDtoQuery.Build(builder =>
                builder.WithRegistrationId(request.RegistrationId)),
            context.CancellationToken)).SingleOrDefault();

        if (report is null || report.PaymentsCount is null || report.Ratio is null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, "Report not found"));
        }

        return report.Status switch
        {
            "Processing" => new GetReportResponse
            {
                Message = "Report is still processing",
            },
            "Done" => new GetReportResponse
            {
                Report = new Report
                {
                    PaymentsAmount = report.PaymentsCount.Value,
                    Ratio = report.Ratio.Value,
                },
            },
            "Cancelled" => new GetReportResponse
            {
                Message = "Report creation was cancelled",
            },
            _ => throw new ArgumentOutOfRangeException(),
        };
    }
}