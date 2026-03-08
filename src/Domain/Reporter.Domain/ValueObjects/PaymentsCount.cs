using System;

namespace Reporter.Application.Domain.ValueObjects;

public readonly struct PaymentsCount : IComparable<PaymentsCount>
{
    public PaymentsCount(long value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);
        Value = value;
    }

    public long Value { get; }

    public int CompareTo(PaymentsCount other)
    {
        return Value.CompareTo(other.Value);
    }
}