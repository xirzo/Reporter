using Reporter.Domain.Items;
using Reporter.Domain.ValueObjects;
using System;

namespace Reporter.Domain.Reports;

public record Report
{
    public Report(
        ReportId reportId,
        ItemId itemId,
        DateTime startTime,
        DateTime endTime,
        ReportStatus status,
        Ratio? ratio,
        PaymentsCount? paymentsCount)
    {
        ReportId = reportId;
        ItemId = itemId;
        StartTime = startTime;
        EndTime = endTime;
        Status = status;
        Ratio = ratio;
        PaymentsCount = paymentsCount;
    }

    public ReportId ReportId { get; init; }

    public ItemId ItemId { get; init; }

    public DateTime StartTime { get; init; }

    public DateTime EndTime { get; init; }

    public ReportStatus Status { get; private set; }

    public Ratio? Ratio { get; private set; }

    public PaymentsCount? PaymentsCount { get; private set; }

    public void Calculate(long viewsCount, long paymentsCount)
    {
        Status = ReportStatus.Done;
        Ratio = paymentsCount == 0
            ? new Ratio(0)
            : new Ratio((double)paymentsCount / viewsCount);
        PaymentsCount = new PaymentsCount(paymentsCount);
    }

    public void Cancel()
    {
        Status = ReportStatus.Cancelled;
        Ratio = null;
        PaymentsCount = null;
    }
}