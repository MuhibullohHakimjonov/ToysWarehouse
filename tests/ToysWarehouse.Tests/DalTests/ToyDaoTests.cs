using NUnit.Framework;
using ToysWarehouse.Dal;
using ToysWarehouse.Dal.Sources;
using ToysWarehouse.Domain.Criteria;
using ToysWarehouse.Domain.Entities;
using ToysWarehouse.Tests.TestSupport;

namespace ToysWarehouse.Tests.DalTests;

[TestFixture]
public class ToyDaoTests
{
    private InMemoryToySource<PlushToy> _source = null!;

    [SetUp]
    public void SetUp() => _source = new InMemoryToySource<PlushToy>(TestToys.Bear, TestToys.Fox);

    [Test]
    public void Find_Predicate_ReturnsMatchingToys()
    {
        var dao = new ToyDao<PlushToy>(ToyCategory.Plush, _source);

        IReadOnlyList<Toy> toys = dao.Find(ToyPredicates.NameContains("fox"));

        Assert.That(toys, Is.EqualTo(new Toy[] { TestToys.Fox }));
    }

    [Test]
    public void Find_NothingMatches_ReturnsEmptyList()
    {
        var dao = new ToyDao<PlushToy>(ToyCategory.Plush, _source);

        Assert.That(dao.Find(ToyPredicates.HasId(100)), Is.Empty);
    }

    [Test]
    public void Load_WithCache_ReadsSourceOnce()
    {
        var cache = new CachingToySource<PlushToy>(_source);

        cache.Load();
        cache.Load();

        Assert.That(_source.LoadCount, Is.EqualTo(1));
    }

    [Test]
    public void Refresh_WithCache_ReadsSourceAgain()
    {
        var cache = new CachingToySource<PlushToy>(_source);
        cache.Load();

        new ToyDao<PlushToy>(ToyCategory.Plush, cache).Refresh();
        cache.Load();

        Assert.That(_source.RefreshCount, Is.EqualTo(1));
        Assert.That(_source.LoadCount, Is.EqualTo(2));
    }
}
