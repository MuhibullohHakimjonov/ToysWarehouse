using ToysWarehouse.Domain.Entities;

namespace ToysWarehouse.Dal.Sources;

/// <summary>Decorator that keeps the toys of another source in memory until a refresh.</summary>
public sealed class CachingToySource<T> : IToySource<T> where T : Toy
{
    private readonly IToySource<T> _inner;
    private IReadOnlyList<T>? _cache;

    public CachingToySource(IToySource<T> inner)
    {
        ArgumentNullException.ThrowIfNull(inner);
        _inner = inner;
    }

    public IReadOnlyList<T> Load() => _cache ??= _inner.Load();

    public void Refresh()
    {
        _cache = null;
        _inner.Refresh();
    }
}
