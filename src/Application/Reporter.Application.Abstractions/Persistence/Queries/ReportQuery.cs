using Reporter.Application.Domain.Items;
using Reporter.Application.Domain.Reports;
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
        RegistrationId[] registrationIds,
        ItemId[] itemIds,
        ReportStatus[] statuses,
        DateTime? startDate,
        DateTime? endDate)
    {
        RegistrationIds = registrationIds;
        ItemIds = itemIds;
        StartDate = startDate;
        EndDate = endDate;
        Statuses = statuses;
    }

    public RegistrationId[] RegistrationIds { get; }

    public ItemId[] ItemIds { get; }

    public DateTime? StartDate { get; }

    public DateTime? EndDate { get; }

    public ReportStatus[] Statuses { get; }

    public sealed class Builder
    {
        private readonly List<RegistrationId> _registrationIds = [];
        private readonly List<ItemId> _itemIds = [];
        private readonly List<ReportStatus> _statuses = [];
        private DateTime? _startDate;
        private DateTime? _endDate;

        public Builder WithRegistrationId(RegistrationId registrationId)
        {
            _registrationIds.Add(registrationId);
            return this;
        }

        public Builder WithRegistrationIds(IEnumerable<RegistrationId> registrationIds)
        {
            _registrationIds.AddRange(registrationIds);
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

        public ReportQuery Build()
        {
            return new ReportQuery(
                _registrationIds.ToArray(),
                _itemIds.ToArray(),
                _statuses.ToArray(),
                _startDate,
                _endDate);
        }
    }
}