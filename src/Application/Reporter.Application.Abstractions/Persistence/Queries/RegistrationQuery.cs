using Reporter.Domain.Registrations;
using System;
using System.Collections.Generic;

namespace Reporter.Application.Abstractions.Persistence.Queries;

public record RegistrationQuery
{
    public static RegistrationQuery Build(Func<Builder, Builder> action)
    {
        return action(new Builder()).Build();
    }

    private RegistrationQuery(RegistrationId[] registrationIds)
    {
        RegistrationIds = registrationIds;
    }

    public RegistrationId[] RegistrationIds { get; }

    public sealed class Builder
    {
        private readonly List<RegistrationId> _registrationIds = [];

        public Builder WithRegistrationId(RegistrationId reportId)
        {
            _registrationIds.Add(reportId);
            return this;
        }

        public Builder WithRegistrationIds(IEnumerable<RegistrationId> registrationIds)
        {
            _registrationIds.AddRange(registrationIds);
            return this;
        }

        public RegistrationQuery Build()
        {
            return new RegistrationQuery(_registrationIds.ToArray());
        }
    }
}