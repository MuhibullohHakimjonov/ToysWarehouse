using NUnit.Framework;
using ToysWarehouse.Main;
using ToysWarehouse.Main.Config;

namespace ToysWarehouse.Tests.IntegrationTests;

/// <summary>Runs the assembled application on the data files it is shipped with.</summary>
[TestFixture]
public class ApplicationTests
{
    [Test]
    public void Run_TypicalSession_WorksThroughAllLayers()
    {
        string output = Run("find name=bear|fox sort=price", "show 301", "find phones", "exit");

        Assert.That(output, Does.Contain("Toys Warehouse Search System, version"));
        Assert.That(output, Does.Contain("Products found: 5."));
        Assert.That(output, Does.Contain("Silk Road Traders"));
        Assert.That(output, Does.Contain("Error: Unknown category \"phones\""));
        Assert.That(output, Does.Contain("Goodbye!"));
    }

    [Test]
    public void Run_List_ShowsProductsFromCsvAndJsonFiles()
    {
        string output = Run("list", "exit");

        Assert.That(output, Does.Contain("Teddy Bear Classic"));
        Assert.That(output, Does.Contain("Robo Dog Rex"));
        Assert.That(output, Does.Contain("Products found: 40."));
    }

    private static string Run(params string[] commands)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Resources", "app.properties");
        AppConfiguration configuration = ConfigurationManager.Load(path) with { LogFile = null };

        using var startup = new Startup(configuration);
        using var input = new StringReader(string.Join(Environment.NewLine, commands));
        using var output = new StringWriter();
        startup.CreateView(input, output).Run();
        return output.ToString();
    }
}
