using NUnit.Framework;
using ToysWarehouse.Domain.Criteria;

namespace ToysWarehouse.Tests.DomainTests;

[TestFixture]
public class RangeTests
{
    [TestCase(9, false)]
    [TestCase(10, true)]
    [TestCase(15, true)]
    [TestCase(20, true)]
    [TestCase(21, false)]
    public void Contains_BothBounds_IncludesBounds(int value, bool expected)
    {
        var range = new Range<int>(10, 20);

        Assert.That(range.Contains(value), Is.EqualTo(expected));
    }

    [Test]
    public void Contains_NoLowerBound_AcceptsSmallValues()
    {
        var range = new Range<int>(null, 20);

        Assert.That(range.Contains(int.MinValue), Is.True);
        Assert.That(range.Contains(21), Is.False);
    }

    [Test]
    public void Contains_NoUpperBound_AcceptsLargeValues()
    {
        var range = new Range<int>(10, null);

        Assert.That(range.Contains(int.MaxValue), Is.True);
        Assert.That(range.Contains(9), Is.False);
    }

    [Test]
    public void Constructor_MinExceedsMax_Throws()
    {
        Assert.Throws<ArgumentException>(() => new Range<int>(20, 10));
    }
}
