using NUnit.Framework;
using ToysWarehouse.Dal;
using ToysWarehouse.Domain.Entities;

namespace ToysWarehouse.Tests.DalTests;

[TestFixture]
public class ToyDaoFactoryTests
{
    [Test]
    public void GetDao_EveryCategory_ReturnsItsDao()
    {
        var factory = new ToyDaoFactory(CreateSettings("toys.csv"));

        foreach (ToyCategory category in Enum.GetValues<ToyCategory>())
        {
            Assert.That(factory.GetDao(category).Category, Is.EqualTo(category));
        }

        Assert.That(factory.GetAllDaos().Count, Is.EqualTo(Enum.GetValues<ToyCategory>().Length));
    }

    [Test]
    public void Constructor_FileNotConfigured_Throws()
    {
        var settings = new DaoSettings(new Dictionary<ToyCategory, string>(), UseCache: false);

        Assert.Throws<DaoException>(() => new ToyDaoFactory(settings));
    }

    [Test]
    public void Constructor_UnsupportedFormat_Throws()
    {
        Assert.Throws<DaoException>(() => new ToyDaoFactory(CreateSettings("toys.xml")));
    }

    private static DaoSettings CreateSettings(string path) =>
        new(Enum.GetValues<ToyCategory>().ToDictionary(category => category, _ => path), UseCache: true);
}
