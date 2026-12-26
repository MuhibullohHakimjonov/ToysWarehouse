using NUnit.Framework;
using ToysWarehouse.Domain.Criteria;
using ToysWarehouse.Domain.Entities;
using ToysWarehouse.Tests.TestSupport;

namespace ToysWarehouse.Tests.DomainTests;

[TestFixture]
public class PredicateTests
{
    private static readonly IPredicate<Toy> True = new LambdaPredicate<Toy>(_ => true);
    private static readonly IPredicate<Toy> False = new LambdaPredicate<Toy>(_ => false);

    [Test]
    public void And_ReturnsTrueOnlyWhenBothAreTrue()
    {
        Assert.That(True.And(True).Test(TestToys.Bear), Is.True);
        Assert.That(True.And(False).Test(TestToys.Bear), Is.False);
        Assert.That(False.And(True).Test(TestToys.Bear), Is.False);
    }

    [Test]
    public void Or_ReturnsFalseOnlyWhenBothAreFalse()
    {
        Assert.That(True.Or(False).Test(TestToys.Bear), Is.True);
        Assert.That(False.Or(True).Test(TestToys.Bear), Is.True);
        Assert.That(False.Or(False).Test(TestToys.Bear), Is.False);
    }

    [Test]
    public void Not_InvertsResult()
    {
        Assert.That(True.Not().Test(TestToys.Bear), Is.False);
        Assert.That(False.Not().Test(TestToys.Bear), Is.True);
    }

    [Test]
    public void NameContains_IgnoresCase()
    {
        IPredicate<Toy> predicate = ToyPredicates.NameContains("BEAR");

        Assert.That(predicate.Test(TestToys.Bear), Is.True);
        Assert.That(predicate.Test(TestToys.Fox), Is.False);
    }

    [Test]
    public void BatteryPowered_AcceptsOnlyToysWithBatteries()
    {
        IPredicate<Toy> predicate = ToyPredicates.BatteryPowered();

        Assert.That(predicate.Test(TestToys.Robot), Is.True);
        Assert.That(predicate.Test(TestToys.Bear), Is.False);
    }

    [Test]
    public void Combination_BearsCheaperThan25_AcceptsOnlyMatchingToy()
    {
        IPredicate<Toy> predicate = ToyPredicates.NameContains("bear")
            .And(ToyPredicates.PriceIn(new Range<decimal>(null, 25m)));

        Assert.That(predicate.Test(TestToys.Bear), Is.True);
        Assert.That(predicate.Test(TestToys.BearGame), Is.False);
        Assert.That(predicate.Test(TestToys.Fox), Is.False);
    }
}
