using ToysWarehouse.Domain.Criteria;
using ToysWarehouse.Domain.Entities;

namespace ToysWarehouse.Service;

/// <summary>Search parameters. A parameter that is not set does not restrict the result.</summary>
public sealed record SearchCriteria
{
    public ToyCategory? Category { get; init; }

    /// <summary>The name must contain at least one of these texts.</summary>
    public IReadOnlyList<string> Names { get; init; } = [];

    /// <summary>The manufacturer must contain at least one of these texts.</summary>
    public IReadOnlyList<string> Manufacturers { get; init; } = [];

    /// <summary>Neither the name nor the manufacturer may contain any of these texts.</summary>
    public IReadOnlyList<string> Excluded { get; init; } = [];

    public Range<decimal>? Price { get; init; }

    public Range<int>? Quantity { get; init; }

    /// <summary>Age of the child the toy is meant for.</summary>
    public int? ChildAge { get; init; }

    public bool? IsInStock { get; init; }

    public bool? IsBatteryPowered { get; init; }
}
