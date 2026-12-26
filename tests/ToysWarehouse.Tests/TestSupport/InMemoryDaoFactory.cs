using ToysWarehouse.Dal;
using ToysWarehouse.Domain.Entities;

namespace ToysWarehouse.Tests.TestSupport;

/// <summary>Provides DAOs over <see cref="TestToys"/>.</summary>
internal sealed class InMemoryDaoFactory : IToyDaoFactory
{
    private readonly IToyDao[] _daos =
    [
        new ToyDao<PlushToy>(ToyCategory.Plush, new InMemoryToySource<PlushToy>(TestToys.Bear, TestToys.Fox)),
        new ToyDao<BoardGame>(ToyCategory.BoardGame, new InMemoryToySource<BoardGame>(TestToys.BearGame)),
        new ToyDao<ToyRobot>(ToyCategory.Robot, new InMemoryToySource<ToyRobot>(TestToys.Robot))
    ];

    public IToyDao GetDao(ToyCategory category) =>
        _daos.FirstOrDefault(dao => dao.Category == category)
        ?? throw new DaoException($"No test data for {category}.");

    public IReadOnlyCollection<IToyDao> GetAllDaos() => _daos;
}
