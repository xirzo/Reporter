using System;
using System.Collections.Generic;

namespace Reporter.Application.Contracts.Reports.Queries;

public record ReportDtoQuery
{
    public static ReportDtoQuery Build(Func<Builder, Builder> action)
    {
        return action(new Builder()).Build();
    }

    private ReportDtoQuery(long[] registrationIds, DateTime? startDate, DateTime? endDate, string[] statuses)
    {
        RegistrationIds = registrationIds;
        StartDate = startDate;
        EndDate = endDate;
        Statuses = statuses;
    }

    public long[] RegistrationIds { get; }

    public DateTime? StartDate { get; }

    public DateTime? EndDate { get; }

    public string[] Statuses { get; }

    public sealed class Builder
    {
        private readonly List<long> _registrationIds = [];
        private readonly List<string> _statuses = [];
        private DateTime? _startDate;
        private DateTime? _endDate;

        public Builder WithRegistrationId(long registrationId)
        {
            _registrationIds.Add(registrationId);
            return this;
        }

        public Builder WithRegistrationIds(IEnumerable<long> registrationIds)
        {
            _registrationIds.AddRange(registrationIds);
            return this;
        }

        public Builder WithStatus(string status)
        {
            _statuses.Add(status);
            return this;
        }

        public Builder WithStatuses(IEnumerable<string> statuses)
        {
            _statuses.AddRange(statuses);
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

        public ReportDtoQuery Build()
        {
            return new ReportDtoQuery(_registrationIds.ToArray(), _startDate, _endDate, _statuses.ToArray());
        }
    }
}