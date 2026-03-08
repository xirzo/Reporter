using Reporter.Application.Domain.Items;
using System;
using System.Collections.Generic;

namespace Reporter.Application.Abstractions.Persistence.Queries;

public record ActionQuery
{
    public static ActionQuery Build(Func<Builder, Builder> action)
    {
        return action(new Builder()).Build();
    }

    private ActionQuery(ItemId[] itemIds, DateTime? startDate, DateTime? endDate)
    {
        ItemIds = itemIds;
        StartDate = startDate;
        EndDate = endDate;
    }

    public ItemId[] ItemIds { get; }

    public DateTime? StartDate { get; }

    public DateTime? EndDate { get; }

    public sealed class Builder
    {
        private readonly List<ItemId> _itemIds = [];
        private DateTime? _startDate;
        private DateTime? _endDate;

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

        public ActionQuery Build()
        {
            return new ActionQuery(_itemIds.ToArray(), _startDate, _endDate);
        }
    }
}