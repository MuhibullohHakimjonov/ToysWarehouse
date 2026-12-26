using NUnit.Framework;
using ToysWarehouse.Dal;
using ToysWarehouse.Domain.Criteria;
using ToysWarehouse.Domain.Entities;
using ToysWarehouse.Service;
using ToysWarehouse.Tests.TestSupport;

namespace ToysWarehouse.Tests.ServiceTests;

[TestFixture]
public class ToyServiceTests
{
    private IToyService _service = null!;

    [SetUp]
    public void SetUp() => _service = new ToyServiceFactory(new InMemoryDaoFactory()).Create();

    [Test]
    public void Search_NoCriteria_ReturnsAllCategoriesSortedById()
    {
        Assert.That(Search(new SearchCriteria()), Is.EqualTo(new[] { 1, 2, 3, 4 }));
    }

    [Test]
    public void Search_Category_ReturnsOnlyThatCategory()
    {
        Assert.That(Search(new SearchCriteria { Category = ToyCategory.Plush }), Is.EqualTo(new[] { 1, 2 }));
    }

    [Test]
    public void Search_SeveralNames_ReturnsToysMatchingAnyOfThem()
    {
        Assert.That(Search(new SearchCriteria { Names = ["fox", "dog"] }), Is.EqualTo(new[] { 2, 4 }));
    }

    [Test]
    public void Search_SeveralManufacturers_ReturnsToysMatchingAnyOfThem()
    {
        Assert.That(Search(new SearchCriteria { Manufacturers = ["soft", "tech"] }), Is.EqualTo(new[] { 1, 4 }));
    }

    [Test]
    public void Search_Excluded_ChecksNameAndManufacturer()
    {
        Assert.That(Search(new SearchCriteria { Excluded = ["bear", "tech"] }), Is.EqualTo(new[] { 2 }));
    }

    [Test]
    public void Search_PriceRange_IncludesBounds()
    {
        var criteria = new SearchCriteria { Price = new Range<decimal>(20m, 30m) };

        Assert.That(Search(criteria), Is.EqualTo(new[] { 1, 3 }));
    }

    [Test]
    public void Search_QuantityRange_ReturnsMatchingToys()
    {
        Assert.That(Search(new SearchCriteria { Quantity = new Range<int>(3, null) }), Is.EqualTo(new[] { 1, 3 }));
    }

    [Test]
    public void Search_ChildAge_ReturnsSuitableToys()
    {
        Assert.That(Search(new SearchCriteria { ChildAge = 4 }), Is.EqualTo(new[] { 1, 2 }));
    }

    [TestCase(true, new[] { 1, 3, 4 })]
    [TestCase(false, new[] { 2 })]
    public void Search_InStock_ReturnsMatchingToys(bool isInStock, int[] expectedIds)
    {
        Assert.That(Search(new SearchCriteria { IsInStock = isInStock }), Is.EqualTo(expectedIds));
    }

    [TestCase(true, new[] { 4 })]
    [TestCase(false, new[] { 1, 2, 3 })]
    public void Search_BatteryPowered_ReturnsMatchingToys(bool isBatteryPowered, int[] expectedIds)
    {
        Assert.That(Search(new SearchCriteria { IsBatteryPowered = isBatteryPowered }), Is.EqualTo(expectedIds));
    }

    [Test]
    public void Search_SeveralCriteria_AppliesAllOfThem()
    {
        var criteria = new SearchCriteria { Names = ["bear"], Price = new Range<decimal>(null, 25m), IsInStock = true };

        Assert.That(Search(criteria), Is.EqualTo(new[] { 1 }));
    }

    [Test]
    public void Search_NothingMatches_ReturnsEmptyList()
    {
        Assert.That(Search(new SearchCriteria { Names = ["unicorn"] }), Is.Empty);
    }

    [TestCase(SortField.Id, new[] { 1, 2, 3, 4 })]
    [TestCase(SortField.Name, new[] { 3, 1, 2, 4 })]
    [TestCase(SortField.Category, new[] { 1, 2, 3, 4 })]
    [TestCase(SortField.Manufacturer, new[] { 2, 1, 3, 4 })]
    [TestCase(SortField.Price, new[] { 2, 1, 3, 4 })]
    [TestCase(SortField.Quantity, new[] { 2, 4, 3, 1 })]
    [TestCase(SortField.Age, new[] { 1, 2, 4, 3 })]
    public void Search_SortField_OrdersResult(SortField field, int[] expectedIds)
    {
        Assert.That(Search(new SearchCriteria(), new SortOrder(field)), Is.EqualTo(expectedIds));
    }

    [Test]
    public void Search_DescendingOrder_ReversesResult()
    {
        var order = new SortOrder(SortField.Price, IsDescending: true);

        Assert.That(Search(new SearchCriteria(), order), Is.EqualTo(new[] { 4, 3, 1, 2 }));
    }

    [Test]
    public void Search_NegativeValues_ThrowsServiceException()
    {
        Assert.Throws<ServiceException>(() => Search(new SearchCriteria { ChildAge = -1 }));
        Assert.Throws<ServiceException>(() => Search(new SearchCriteria { Price = new Range<decimal>(-1m, null) }));
        Assert.Throws<ServiceException>(() => Search(new SearchCriteria { Quantity = new Range<int>(null, -1) }));
    }

    [Test]
    public void FindById_ExistingId_ReturnsAllDetails()
    {
        ToyDto toy = _service.FindById(3)!;

        Assert.That(toy.Name, Is.EqualTo("Bear Race"));
        Assert.That(toy.Category, Is.EqualTo(ToyCategory.BoardGame));
        Assert.That(toy.Price, Is.EqualTo(30m));
        Assert.That(toy.Attributes.Count, Is.EqualTo(2));
    }

    [Test]
    public void FindById_UnknownId_ReturnsNull()
    {
        Assert.That(_service.FindById(100), Is.Null);
    }

    [Test]
    public void FindById_NotPositiveId_ThrowsServiceException()
    {
        Assert.Throws<ServiceException>(() => _service.FindById(0));
    }

    [Test]
    public void GetStatistics_ReturnsTotalsForEachCategory()
    {
        var expected = new[]
        {
            new CategoryStatistics(ToyCategory.Plush, 2, 10, 200m),
            new CategoryStatistics(ToyCategory.BoardGame, 1, 4, 120m),
            new CategoryStatistics(ToyCategory.Robot, 1, 2, 150m)
        };

        Assert.That(_service.GetStatistics(), Is.EqualTo(expected));
    }

    [Test]
    public void Refresh_ReturnsProductCount()
    {
        Assert.That(_service.Refresh(), Is.EqualTo(4));
    }

    [Test]
    public void AnyOperation_DataSourceFails_WrapsDaoException()
    {
        var service = new ToyService(new FailingDaoFactory());
        TestDelegate[] operations =
        [
            () => service.Search(new SearchCriteria(), SortOrder.Default),
            () => service.FindById(1),
            () => service.GetStatistics(),
            () => service.Refresh()
        ];

        foreach (TestDelegate operation in operations)
        {
            var exception = Assert.Throws<ServiceException>(operation);
            Assert.That(exception!.InnerException, Is.InstanceOf<DaoException>());
            Assert.That(exception.Message, Does.Contain(FailingDaoFactory.Message));
        }
    }

    [Test]
    public void Constructor_NullFactory_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new ToyService(null!));
    }

    private int[] Search(SearchCriteria criteria, SortOrder? sortOrder = null) =>
        _service.Search(criteria, sortOrder ?? SortOrder.Default).Select(toy => toy.Id).ToArray();
}
