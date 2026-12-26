namespace ToysWarehouse.Service;

/// <summary>Business operations on the toy inventory.</summary>
public interface IToyService
{
    /// <exception cref="ServiceException">The criteria are invalid or the data cannot be read.</exception>
    IReadOnlyList<ToyDto> Search(SearchCriteria criteria, SortOrder sortOrder);

    /// <returns>The toy, or <c>null</c> when there is no toy with this ID.</returns>
    /// <exception cref="ServiceException">The ID is invalid or the data cannot be read.</exception>
    ToyDto? FindById(int id);

    /// <exception cref="ServiceException">The data cannot be read.</exception>
    IReadOnlyList<CategoryStatistics> GetStatistics();

    /// <summary>Reloads the inventory and returns the number of products in it.</summary>
    /// <exception cref="ServiceException">The data cannot be read.</exception>
    int Refresh();
}
