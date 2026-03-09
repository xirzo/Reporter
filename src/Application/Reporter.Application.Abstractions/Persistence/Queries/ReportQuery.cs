using Reporter.Domain.Items;
using Reporter.Domain.Reports;
using System;
using System.Collections.Generic;

namespace Reporter.Application.Abstractions.Persistence.Queries;

public record ReportQuery
{
    public static ReportQuery Build(Func<Builder, Builder> action)
    {
        return action(new Builder()).Build();
    }

    private ReportQuery(
        ReportId[] reportIds,
        ItemId[] itemIds,
        ReportStatus[] statuses,
        DateTime? startDate,
        DateTime? endDate,
        Order? order)
    {
        ReportIds = reportIds;
        ItemIds = itemIds;
        StartDate = startDate;
        EndDate = endDate;
        Statuses = statuses;
        OrderByReportId = order;
    }

    public ReportId[] ReportIds { get; }

    public ItemId[] ItemIds { get; }

    public DateTime? StartDate { get; }

    public DateTime? EndDate { get; }

    public ReportStatus[] Statuses { get; }

    public Order? OrderByReportId { get; }

    public enum Order
    {
        Ascending,
        Descending,
    }

    public sealed class Builder
    {
        private readonly List<ReportId> _reportIds = [];
        private readonly List<ItemId> _itemIds = [];
        private readonly List<ReportStatus> _statuses = [];
        private DateTime? _startDate;
        private DateTime? _endDate;
        private Order? _order;

        public Builder WithReportId(ReportId reportId)
        {
            _reportIds.Add(reportId);
            return this;
        }

        public Builder WithReportIds(IEnumerable<ReportId> reportIds)
        {
            _reportIds.AddRange(reportIds);
            return this;
        }

        public Builder WithItemId(ItemId itemId)
        {
            _itemIds.Add(itemId);
            return this;
        }

        public Builder WithItemIds(IEnumerable<ItemId> itemIds)
        {
            _itemIds.AddRange(itemIds);
            return this;
        }

        public Builder WithStartDate(DateTime? startDate)
        {
            _startDate = startDate;
            return this;
        }

        public Builder WithEndDate(DateTime? endDate)
        {
            _endDate = endDate;
            return this;
        }

        public Builder WithStatus(ReportStatus status)
        {
            _statuses.Add(status);
            return this;
        }

        public Builder WithStatuses(IEnumerable<ReportStatus> statuses)
        {
            _statuses.AddRange(statuses);
            return this;
        }

        public Builder WithOrderByReportId(Order order)
        {
            _order = order;
            return this;
        }

        public ReportQuery Build()
        {
            return new ReportQuery(
                _reportIds.ToArray(),
                _itemIds.ToArray(),
                _statuses.ToArray(),
                _startDate,
                _endDate,
                _order);
        }
    }
}