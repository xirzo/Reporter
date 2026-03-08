using System;

namespace Reporter.Application.Domain.ValueObjects;

public readonly struct Ratio : IComparable<Ratio>
{
    public Ratio(double value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);
        Value = value;
    }

    public double Value { get; }

    public int CompareTo(Ratio other)
    {
        return Value.CompareTo(other.Value);
    }
}