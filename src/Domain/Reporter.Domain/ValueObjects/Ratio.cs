using System;

namespace Reporter.Domain.ValueObjects;

public readonly struct Ratio : IComparable<Ratio>
{
    public Ratio(double value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);

        if (double.IsInfinity(value) || double.IsNaN(value))
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "Value must be a finite non-negative number");
        }

        Value = value;
    }

    public double Value { get; }

    public int CompareTo(Ratio other)
    {
        return Value.CompareTo(other.Value);
    }
}