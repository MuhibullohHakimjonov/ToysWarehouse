using NUnit.Framework;
using ToysWarehouse.Domain.Entities;
using ToysWarehouse.Main.Config;
using ToysWarehouse.Tests.TestSupport;
using ToysWarehouse.View;

namespace ToysWarehouse.Tests.IntegrationTests;

[TestFixture]
public class ConfigurationManagerTests
{
    private const string FileName = "app.properties";

    private static readonly string[] ValidLines =
    [
        "# comment",
        "",
        "app.name = Toys",
        "app.version=1.0",
        "app.created=2026-01-01",
        "developer.name=Developer",
        "developer.email=dev@example.com",
        "view=plain",
        "cache=false",
        "log=false",
        "source.plush=plush.csv",
        "source.construction=construction.csv",
        "source.boardgame=boardgames.csv",
        "source.vehicle=vehicles.csv",
        "source.robot=robots.json"
    ];

    private TemporaryDirectory _directory = null!;

    [SetUp]
    public void SetUp() => _directory = new TemporaryDirectory();

    [TearDown]
    public void TearDown() => _directory.Dispose();

    [Test]
    public void Load_ValidFile_ReturnsConfiguration()
    {
        AppConfiguration configuration = ConfigurationManager.Load(_directory.Write(FileName, ValidLines));

        Assert.That(configuration.Info.Name, Is.EqualTo("Toys"));
        Assert.That(configuration.View, Is.EqualTo(ViewType.Plain));
        Assert.That(configuration.Dao.UseCache, Is.False);
        Assert.That(configuration.Dao.SourceFiles[ToyCategory.Robot], Is.EqualTo(_directory.GetPath("robots.json")));
        Assert.That(configuration.LogFile, Is.Null);
    }

    [Test]
    public void Load_MissingFile_Throws()
    {
        Assert.Throws<ConfigurationException>(() => ConfigurationManager.Load(_directory.GetPath("none.properties")));
    }

    [TestCase("cache=false", "", "cache")]
    [TestCase("cache=false", "cache=maybe", "cache")]
    [TestCase("view=plain", "view=hologram", "view")]
    [TestCase("source.plush=plush.csv", "", "source.plush")]
    [TestCase("log=false", "log=true", "log.file")]
    [TestCase("log=false", "nonsense", "nonsense")]
    public void Load_InvalidSetting_ThrowsAndNamesIt(string original, string replacement, string expectedDetail)
    {
        string[] lines = ValidLines.Select(line => line == original ? replacement : line).ToArray();
        string path = _directory.Write(FileName, lines);

        var exception = Assert.Throws<ConfigurationException>(() => ConfigurationManager.Load(path));

        Assert.That(exception!.Message, Does.Contain(expectedDetail));
    }
}
