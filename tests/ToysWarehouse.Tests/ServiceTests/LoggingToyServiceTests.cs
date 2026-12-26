using NUnit.Framework;
using ToysWarehouse.Service;
using ToysWarehouse.Tests.TestSupport;

namespace ToysWarehouse.Tests.ServiceTests;

[TestFixture]
public class LoggingToyServiceTests
{
    private StringWriter _log = null!;

    [SetUp]
    public void SetUp() => _log = new StringWriter();

    [TearDown]
    public void TearDown() => _log.Dispose();

    [Test]
    public void Search_Success_ReturnsResultAndLogsIt()
    {
        IToyService service = new ToyServiceFactory(new InMemoryDaoFactory(), _log).Create();

        IReadOnlyList<ToyDto> toys = service.Search(new SearchCriteria(), SortOrder.Default);

        Assert.That(toys.Count, Is.EqualTo(4));
        Assert.That(_log.ToString(), Does.Contain("INFO Search: 4 found"));
    }

    [Test]
    public void Search_Failure_LogsErrorAndRethrows()
    {
        IToyService service = new ToyServiceFactory(new FailingDaoFactory(), _log).Create();

        Assert.Throws<ServiceException>(() => service.Search(new SearchCriteria(), SortOrder.Default));

        Assert.That(_log.ToString(), Does.Contain("ERROR Search"));
        Assert.That(_log.ToString(), Does.Contain(FailingDaoFactory.Message));
    }

    [Test]
    public void OtherOperations_AreLogged()
    {
        IToyService service = new ToyServiceFactory(new InMemoryDaoFactory(), _log).Create();

        service.FindById(1);
        service.GetStatistics();
        service.Refresh();

        Assert.That(_log.ToString(), Does.Contain("FindById(1): found"));
        Assert.That(_log.ToString(), Does.Contain("GetStatistics: 3 categories"));
        Assert.That(_log.ToString(), Does.Contain("Refresh: 4 loaded"));
    }
}
