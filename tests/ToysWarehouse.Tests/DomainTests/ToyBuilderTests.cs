using NUnit.Framework;
using ToysWarehouse.Domain.Entities;
using ToysWarehouse.Tests.TestSupport;

namespace ToysWarehouse.Tests.DomainTests;

[TestFixture]
public class ToyBuilderTests
{
    [Test]
    public void Build_AllValuesSet_CreatesToyWithThoseValues()
    {
        PlushToy toy = TestToys.Bear;

        Assert.That(toy.Id, Is.EqualTo(1));
        Assert.That(toy.Name, Is.EqualTo("Brown Bear"));
        Assert.That(toy.Manufacturer, Is.EqualTo("SoftPaws"));
        Assert.That(toy.Price, Is.EqualTo(20m));
        Assert.That(toy.Quantity, Is.EqualTo(10));
        Assert.That(toy.MinimumAge, Is.EqualTo(0));
        Assert.That(toy.Material, Is.EqualTo("cotton"));
        Assert.That(toy.HeightCm, Is.EqualTo(30));
        Assert.That(toy.Category, Is.EqualTo(ToyCategory.Plush));
    }

    [Test]
    public void Build_RequiredValueMissing_Throws()
    {
        PlushToy.Builder builder = new PlushToy.Builder().WithId(1).WithName("Bear").WithManufacturer("SoftPaws");

        var exception = Assert.Throws<InvalidOperationException>(() => builder.Build());

        Assert.That(exception!.Message, Does.Contain("Price is required"));
    }

    [Test]
    public void Build_SpecificValueMissing_Throws()
    {
        ConstructionSet.Builder builder = new ConstructionSet.Builder()
            .WithId(1).WithName("Castle").WithManufacturer("BrickLand").WithPrice(10m).WithPieceCount(5);

        var exception = Assert.Throws<InvalidOperationException>(() => builder.Build());

        Assert.That(exception!.Message, Does.Contain("Theme is required"));
    }

    [Test]
    public void Build_MaxPlayersLessThanMinPlayers_Throws()
    {
        BoardGame.Builder builder = new BoardGame.Builder()
            .WithId(1).WithName("Game").WithManufacturer("TableTales").WithPrice(10m)
            .WithMinPlayers(4).WithMaxPlayers(2).WithDurationMinutes(30);

        Assert.Throws<InvalidOperationException>(() => builder.Build());
    }

    [TestCase(0)]
    [TestCase(-5)]
    public void WithPrice_NotPositive_Throws(int price)
    {
        Assert.Throws<ArgumentException>(() => new PlushToy.Builder().WithPrice(price));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void WithId_NotPositive_Throws(int id)
    {
        Assert.Throws<ArgumentException>(() => new PlushToy.Builder().WithId(id));
    }

    [Test]
    public void WithQuantity_Negative_Throws()
    {
        Assert.Throws<ArgumentException>(() => new PlushToy.Builder().WithQuantity(-1));
    }

    [TestCase("")]
    [TestCase("   ")]
    public void WithName_Blank_Throws(string name)
    {
        Assert.Throws<ArgumentException>(() => new PlushToy.Builder().WithName(name));
    }

    [Test]
    public void WithName_SurroundedBySpaces_TrimsName()
    {
        PlushToy toy = new PlushToy.Builder()
            .WithId(1).WithName("  Bear ").WithManufacturer("SoftPaws").WithPrice(1m)
            .WithMaterial("cotton").WithHeightCm(10)
            .Build();

        Assert.That(toy.Name, Is.EqualTo("Bear"));
    }
}
