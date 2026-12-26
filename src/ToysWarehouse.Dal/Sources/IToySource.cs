using ToysWarehouse.Domain.Entities;

namespace ToysWarehouse.Dal.Sources;

/// <summary>Supplies the toys of one category, hiding where they are stored.</summary>
public interface IToySource<out T> where T : Toy
{
    IReadOnlyList<T> Load();

    /// <summary>Discards any data kept in memory.</summary>
    void Refresh();
}
