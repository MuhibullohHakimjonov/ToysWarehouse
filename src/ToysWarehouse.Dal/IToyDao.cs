using ToysWarehouse.Domain.Criteria;
using ToysWarehouse.Domain.Entities;

namespace ToysWarehouse.Dal;

/// <summary>Gives access to the toys of one category.</summary>
public interface IToyDao
{
    ToyCategory Category { get; }

    /// <exception cref="DaoException">The data source is unavailable or malformed.</exception>
    IReadOnlyList<Toy> Find(IPredicate<Toy> predicate);

    /// <summary>Makes the next search read the data source again.</summary>
    void Refresh();
}
