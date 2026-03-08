using System;
using System.Collections.Generic;

namespace Reporter.Application.Contracts.Actions.Queries;

public sealed record ActionDtoQuery
{
    public static ActionDtoQuery Build(Func<Builder, Builder> action)
    {
        return action(new Builder()).Build();
    }

    private ActionDtoQuery(long[] itemIds, DateTime? startDate, DateTime? endDate)
    {
        ItemIds = itemIds;
        StartDate = startDate;
        EndDate = endDate;
    }

    public long[] ItemIds { get; }

    public DateTime? StartDate { get; }

    public DateTime? EndDate { get; }

    public sealed class Builder
    {
        private readonly List<long> _itemIds = [];
        private DateTime? _startDate;
        private DateTime? _endDate;

        public Builder WithItemId(long itemId)
        {
            _itemIds.Add(itemId);
            return this;
        }

        public Builder WithItemIds(IEnumerable<long> itemIds)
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

        public ActionDtoQuery Build()
        {
            return new ActionDtoQuery(_itemIds.ToArray(), _startDate, _endDate);
        }
    }
}