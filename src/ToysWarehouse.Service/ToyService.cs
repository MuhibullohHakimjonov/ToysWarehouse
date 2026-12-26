using ToysWarehouse.Dal;
using ToysWarehouse.Domain.Criteria;
using ToysWarehouse.Domain.Entities;

namespace ToysWarehouse.Service;

public sealed class ToyService : IToyService
{
    private readonly IToyDaoFactory _daoFactory;

    public ToyService(IToyDaoFactory daoFactory)
    {
        ArgumentNullException.ThrowIfNull(daoFactory);
        _daoFactory = daoFactory;
    }

    public IReadOnlyList<ToyDto> Search(SearchCriteria criteria, SortOrder sortOrder)
    {
        ArgumentNullException.ThrowIfNull(criteria);
        ArgumentNullException.ThrowIfNull(sortOrder);
        Validate(criteria);

        IPredicate<Toy> predicate = SearchCriteriaConverter.ToPredicate(criteria);
        return Execute(() =>
        {
            IEnumerable<Toy> toys = SelectDaos(criteria.Category).SelectMany(dao => dao.Find(predicate));
            return Sort(toys, sortOrder).Select(ToyDto.FromEntity).ToList();
        });
    }

    public ToyDto? FindById(int id)
    {
        if (id <= 0)
        {
            throw new ServiceException($"ID must be greater than zero, but was {id}.");
        }

        return Execute(() =>
        {
            Toy? toy = FindInAllCategories(ToyPredicates.HasId(id)).FirstOrDefault();
            return toy is null ? null : ToyDto.FromEntity(toy);
        });
    }

    public IReadOnlyList<CategoryStatistics> GetStatistics() => Execute(() =>
        _daoFactory.GetAllDaos()
            .OrderBy(dao => dao.Category)
            .Select(dao => Summarize(dao.Category, dao.Find(ToyPredicates.Any())))
            .ToList());

    public int Refresh() => Execute(() =>
    {
        foreach (IToyDao dao in _daoFactory.GetAllDaos())
        {
            dao.Refresh();
        }

        return FindInAllCategories(ToyPredicates.Any()).Count();
    });

    private static void Validate(SearchCriteria criteria)
    {
        if (criteria.ChildAge < 0)
        {
            throw new ServiceException($"Age must not be negative, but was {criteria.ChildAge}.");
        }

        if (criteria.Price is { Min: < 0 } or { Max: < 0 })
        {
            throw new ServiceException("Price must not be negative.");
        }

        if (criteria.Quantity is { Min: < 0 } or { Max: < 0 })
        {
            throw new ServiceException("Quantity must not be negative.");
        }
    }

    private static CategoryStatistics Summarize(ToyCategory category, IReadOnlyList<Toy> toys) =>
        new(category, toys.Count, toys.Sum(toy => toy.Quantity), toys.Sum(toy => toy.TotalValue));

    private static IEnumerable<Toy> Sort(IEnumerable<Toy> toys, SortOrder sortOrder)
    {
        Func<Toy, IComparable> key = sortOrder.Field switch
        {
            SortField.Id => toy => toy.Id,
            SortField.Name => toy => toy.Name.ToUpperInvariant(),
            SortField.Category => toy => toy.Category,
            SortField.Manufacturer => toy => toy.Manufacturer.ToUpperInvariant(),
            SortField.Price => toy => toy.Price,
            SortField.Quantity => toy => toy.Quantity,
            SortField.Age => toy => toy.MinimumAge,
            _ => throw new ServiceException($"Sorting by {sortOrder.Field} is not supported.")
        };

        IOrderedEnumerable<Toy> sorted = sortOrder.IsDescending ? toys.OrderByDescending(key) : toys.OrderBy(key);
        return sorted.ThenBy(toy => toy.Id);
    }

    /// <summary>Runs an operation and translates data layer errors into service layer errors.</summary>
    private static T Execute<T>(Func<T> operation)
    {
        try
        {
            return operation();
        }
        catch (DaoException exception)
        {
            throw new ServiceException($"The inventory is unavailable. {exception.Message}", exception);
        }
    }

    private IEnumerable<IToyDao> SelectDaos(ToyCategory? category) =>
        category is { } value ? [_daoFactory.GetDao(value)] : _daoFactory.GetAllDaos();

    private IEnumerable<Toy> FindInAllCategories(IPredicate<Toy> predicate) =>
        _daoFactory.GetAllDaos().SelectMany(dao => dao.Find(predicate));
}
