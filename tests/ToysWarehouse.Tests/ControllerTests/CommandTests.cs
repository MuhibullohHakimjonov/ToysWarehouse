using NUnit.Framework;
using ToysWarehouse.Controller;
using ToysWarehouse.Dal;
using ToysWarehouse.Service;
using ToysWarehouse.Tests.TestSupport;

namespace ToysWarehouse.Tests.ControllerTests;

/// <summary>Checks every command through the controller, the way the view uses it.</summary>
[TestFixture]
public class CommandTests
{
    private const int IdColumn = 0;

    private IController _controller = null!;

    [SetUp]
    public void SetUp() => _controller = CreateController(new InMemoryDaoFactory());

    [TestCase("list", new[] { "1", "2", "3", "4" })]
    [TestCase("list price", new[] { "2", "1", "3", "4" })]
    [TestCase("list PRICE:DESC", new[] { "4", "3", "1", "2" })]
    [TestCase("find all", new[] { "1", "2", "3", "4" })]
    [TestCase("find plush", new[] { "1", "2" })]
    [TestCase("find BoardGames", new[] { "3" })]
    [TestCase("find name=bear", new[] { "1", "3" })]
    [TestCase("find name=fox|dog", new[] { "2", "4" })]
    [TestCase("find name=\"red fox\"", new[] { "2" })]
    [TestCase("find manufacturer=tech", new[] { "4" })]
    [TestCase("find exclude=bear", new[] { "2", "4" })]
    [TestCase("find price=20;30", new[] { "1", "3" })]
    [TestCase("find price=;20", new[] { "1", "2" })]
    [TestCase("find price=30;", new[] { "3", "4" })]
    [TestCase("find quantity=1;5", new[] { "3", "4" })]
    [TestCase("find age=4", new[] { "1", "2" })]
    [TestCase("find instock=no", new[] { "2" })]
    [TestCase("find battery=yes", new[] { "4" })]
    [TestCase("find plush instock=yes price=10;50", new[] { "1" })]
    [TestCase("find name=bear sort=price:desc", new[] { "3", "1" })]
    [TestCase("price 15 30", new[] { "2", "1", "3" })]
    public void Execute_SearchCommand_ReturnsExpectedToys(string input, string[] expectedIds)
    {
        Response response = _controller.Execute(input);

        Assert.That(response.IsSuccess, Is.True);
        Assert.That(response.Table!.Rows.Select(row => row[IdColumn]).ToArray(), Is.EqualTo(expectedIds));
    }

    [TestCase("find name=unicorn")]
    [TestCase("price 1000 2000")]
    [TestCase("show 100")]
    public void Execute_NothingMatches_SaysNothingWasFound(string input)
    {
        Response response = _controller.Execute(input);

        Assert.That(response.IsSuccess, Is.True);
        Assert.That(response.Table, Is.Null);
        Assert.That(response.Message, Does.Contain("found"));
        Assert.That(response.Message, Does.Contain("No product"));
    }

    [TestCase("", "enter a command")]
    [TestCase("dance", "Unknown command")]
    [TestCase("find", "at least one parameter")]
    [TestCase("find phones", "Unknown category")]
    [TestCase("find 1", "Unknown category")]
    [TestCase("find all colour=red", "Unknown parameter")]
    [TestCase("find all bear", "is not a parameter")]
    [TestCase("find name=", "must not be empty")]
    [TestCase("find name=a name=b", "more than once")]
    [TestCase("find price=10", "must be a range")]
    [TestCase("find price=;", "must be a range")]
    [TestCase("find price=a;b", "must be a number")]
    [TestCase("find price=30;20", "Invalid price range")]
    [TestCase("find price=-5;20", "must not be negative")]
    [TestCase("find quantity=1.5;2", "whole number")]
    [TestCase("find age=old", "whole number")]
    [TestCase("find age=-1", "must not be negative")]
    [TestCase("find instock=maybe", "yes or no")]
    [TestCase("find all sort=colour", "Unknown sort field")]
    [TestCase("find all sort=price:up", "Sort order")]
    [TestCase("list price name", "Too many parameters")]
    [TestCase("list colour", "Unknown sort field")]
    [TestCase("price 10", "Two prices")]
    [TestCase("price ten 20", "must be a number")]
    [TestCase("price 20 10", "Invalid price range")]
    [TestCase("show", "One product ID")]
    [TestCase("show bear", "whole number")]
    [TestCase("show 0", "greater than zero")]
    [TestCase("help dance", "Unknown command")]
    public void Execute_InvalidInput_ReturnsFailureWithReason(string input, string expectedMessage)
    {
        Response response = _controller.Execute(input);

        Assert.That(response.IsSuccess, Is.False);
        Assert.That(response.Message, Does.Contain(expectedMessage));
    }

    [Test]
    public void Execute_Show_ReturnsCommonAndSpecificDetails()
    {
        string[] details = _controller.Execute("show 4").Table!.Rows.Select(row => $"{row[0]}={row[1]}").ToArray();

        Assert.That(details.Contains("Name=Robo Dog"), Is.True);
        Assert.That(details.Contains("Price, USD=75.00"), Is.True);
        Assert.That(details.Contains("Batteries=3"), Is.True);
    }

    [Test]
    public void Execute_Stats_EndsWithTotal()
    {
        IReadOnlyList<string> total = _controller.Execute("stats").Table!.Rows[^1];

        Assert.That(total, Is.EqualTo(new[] { "Total", "4", "16", "470.00" }));
    }

    [Test]
    public void Execute_Refresh_ReportsProductCount()
    {
        Assert.That(_controller.Execute("refresh").Message, Does.Contain("Products: 4"));
    }

    [Test]
    public void Execute_Help_ListsEveryCommand()
    {
        string[] usages = _controller.Execute("help").Table!.Rows.Select(row => row[0].Split(' ')[0]).ToArray();

        Assert.That(
            usages,
            Is.EqualTo(new[] { "list", "find", "price", "show", "stats", "refresh", "help", "exit" }));
    }

    [Test]
    public void Execute_HelpForCommand_ExplainsIt()
    {
        Assert.That(_controller.Execute("help find").Message, Does.Contain("price=MIN;MAX"));
    }

    [Test]
    public void Execute_Exit_AsksToStop()
    {
        Assert.That(_controller.Execute("exit").IsExit, Is.True);
    }

    [TestCase("list")]
    [TestCase("show 1")]
    [TestCase("stats")]
    [TestCase("refresh")]
    public void Execute_DataSourceFails_ReturnsFailure(string input)
    {
        Response response = CreateController(new FailingDaoFactory()).Execute(input);

        Assert.That(response.IsSuccess, Is.False);
        Assert.That(response.Message, Does.Contain(FailingDaoFactory.Message));
    }

    private static IController CreateController(IToyDaoFactory daoFactory) =>
        new ControllerFactory(new ToyServiceFactory(daoFactory)).Create();
}
