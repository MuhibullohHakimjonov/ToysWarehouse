namespace ToysWarehouse.Domain.Criteria;

/// <summary>An inclusive range. A missing bound means the range is open on that side.</summary>
public sealed record Range<T> where T : struct, IComparable<T>
{
    public Range(T? min, T? max)
    {
        if (min is { } lower && max is { } upper && lower.CompareTo(upper) > 0)
        {
            throw new ArgumentException($"The lower bound ({min}) must not exceed the upper bound ({max}).");
        }

        Min = min;
        Max = max;
    }

    public T? Min { get; }

    public T? Max { get; }

    public bool Contains(T value) =>
        (Min is not { } lower || value.CompareTo(lower) >= 0) &&
        (Max is not { } upper || value.CompareTo(upper) <= 0);
}
