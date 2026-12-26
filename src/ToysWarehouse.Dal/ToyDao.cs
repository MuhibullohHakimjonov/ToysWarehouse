using ToysWarehouse.Dal.Sources;
using ToysWarehouse.Domain.Criteria;
using ToysWarehouse.Domain.Entities;

namespace ToysWarehouse.Dal;

public sealed class ToyDao<T> : IToyDao where T : Toy
{
    private readonly IToySource<T> _source;

    public ToyDao(ToyCategory category, IToySource<T> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        Category = category;
        _source = source;
    }

    public ToyCategory Category { get; }

    public IReadOnlyList<Toy> Find(IPredicate<Toy> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        return _source.Load().Where(predicate.Test).ToList<Toy>();
    }

    public void Refresh() => _source.Refresh();
}
