using ToysWarehouse.Dal.Sources;
using ToysWarehouse.Domain.Entities;

namespace ToysWarehouse.Tests.TestSupport;

/// <summary>Replaces a data file and counts how often it is used.</summary>
internal sealed class InMemoryToySource<T> : IToySource<T> where T : Toy
{
    private readonly T[] _toys;

    public InMemoryToySource(params T[] toys)
    {
        _toys = toys;
    }

    public int LoadCount { get; private set; }

    public int RefreshCount { get; private set; }

    public IReadOnlyList<T> Load()
    {
        LoadCount++;
        return _toys;
    }

    public void Refresh() => RefreshCount++;
}
