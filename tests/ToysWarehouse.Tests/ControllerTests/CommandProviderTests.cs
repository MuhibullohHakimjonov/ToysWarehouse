using NUnit.Framework;
using ToysWarehouse.Controller;
using ToysWarehouse.Controller.Commands;
using ToysWarehouse.Service;
using ToysWarehouse.Tests.TestSupport;

namespace ToysWarehouse.Tests.ControllerTests;

[TestFixture]
public class CommandProviderTests
{
    private CommandProvider _provider = null!;

    [SetUp]
    public void SetUp() => _provider = new CommandProvider(new ToyService(new InMemoryDaoFactory()));

    [TestCase("list", typeof(ListCommand))]
    [TestCase("find", typeof(FindCommand))]
    [TestCase("FIND", typeof(FindCommand))]
    [TestCase("Price", typeof(PriceCommand))]
    [TestCase("show", typeof(ShowCommand))]
    [TestCase("stats", typeof(StatisticsCommand))]
    [TestCase("refresh", typeof(RefreshCommand))]
    [TestCase("help", typeof(HelpCommand))]
    [TestCase("exit", typeof(ExitCommand))]
    public void GetCommand_KnownName_ReturnsCommand(string name, Type expectedType)
    {
        Assert.That(_provider.GetCommand(name), Is.InstanceOf(expectedType));
    }

    [TestCase("")]
    [TestCase("dance")]
    public void GetCommand_UnknownName_Throws(string name)
    {
        Assert.Throws<CommandException>(() => _provider.GetCommand(name));
    }

    [Test]
    public void Constructor_NullService_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new CommandProvider(null!));
    }
}
