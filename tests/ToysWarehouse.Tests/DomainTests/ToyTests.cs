using NUnit.Framework;
using ToysWarehouse.Domain.Entities;
using ToysWarehouse.Tests.TestSupport;

namespace ToysWarehouse.Tests.DomainTests;

[TestFixture]
public class ToyTests
{
    [Test]
    public void TotalValue_SeveralUnits_MultipliesPriceByQuantity()
    {
        Assert.That(TestToys.Bear.TotalValue, Is.EqualTo(200m));
    }

    [Test]
    public void IsInStock_DependsOnQuantity()
    {
        Assert.That(TestToys.Bear.IsInStock, Is.True);
        Assert.That(TestToys.Fox.IsInStock, Is.False);
    }

    [TestCase(5, false)]
    [TestCase(6, true)]
    [TestCase(7, true)]
    public void IsSuitableFor_ComparesWithMinimumAge(int childAge, bool expected)
    {
        Assert.That(TestToys.BearGame.IsSuitableFor(childAge), Is.EqualTo(expected));
    }

    [Test]
    public void Attributes_BoardGame_DescribesPlayersAndDuration()
    {
        var expected = new[] { new ToyAttribute("Players", "2-4"), new ToyAttribute("Duration", "20 min") };

        Assert.That(TestToys.BearGame.Attributes, Is.EqualTo(expected));
    }
}
