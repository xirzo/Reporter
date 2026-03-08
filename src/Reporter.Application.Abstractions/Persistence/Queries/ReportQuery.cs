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

    private ReportQuery(RegistrationId[] registrationIds, DateTime? startDate, DateTime? endDate)
    {
        RegistrationIds = registrationIds;
        StartDate = startDate;
        EndDate = endDate;
    }

    public RegistrationId[] RegistrationIds { get; }

    public DateTime? StartDate { get; }

    public DateTime? EndDate { get; }

    public sealed class Builder
    {
        private readonly List<RegistrationId> _registrationIds = [];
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

        public ReportQuery Build()
        {
            return new ReportQuery(_registrationIds.ToArray(), _startDate, _endDate);
        }
    }
}