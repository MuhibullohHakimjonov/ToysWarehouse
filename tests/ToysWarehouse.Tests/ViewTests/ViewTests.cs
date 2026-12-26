using NUnit.Framework;
using ToysWarehouse.Controller;
using ToysWarehouse.View;

namespace ToysWarehouse.Tests.ViewTests;

[TestFixture]
public class ViewTests
{
    private static readonly ApplicationInfo Info = new("Toys", "1.0", "2026-01-01", "Developer", "dev@example.com");

    [Test]
    public void Run_Starts_ShowsApplicationInfoAndMenu()
    {
        string output = Run(ViewType.Console, new StubController(), "exit");

        Assert.That(output, Does.Contain("Toys, version 1.0, created 2026-01-01"));
        Assert.That(output, Does.Contain("Developer: Developer, dev@example.com"));
        Assert.That(output, Does.Contain("help executed"));
    }

    [Test]
    public void Run_SeveralCommands_PassesThemToControllerUntilExit()
    {
        var controller = new StubController();

        Run(ViewType.Console, controller, "first", "second", "exit", "never");

        Assert.That(controller.Inputs, Is.EqualTo(new[] { "help", "first", "second", "exit" }));
    }

    [Test]
    public void Run_InputEnds_Stops()
    {
        var controller = new StubController();

        Run(ViewType.Console, controller, "first");

        Assert.That(controller.Inputs, Is.EqualTo(new[] { "help", "first" }));
    }

    [Test]
    public void Run_FailureResponse_ShowsError()
    {
        Assert.That(Run(ViewType.Console, new StubController(), "fail"), Does.Contain("Error: it failed"));
    }

    [Test]
    public void Run_ConsoleView_AlignsColumns()
    {
        string expected = string.Join(
            Environment.NewLine,
            "Name  Price",
            "----  -----",
            "Bear   5.00",
            "Fox   10.00");

        Assert.That(Run(ViewType.Console, new StubController(), "table"), Does.Contain(expected));
    }

    [Test]
    public void Run_PlainView_NamesEveryValue()
    {
        Assert.That(Run(ViewType.Plain, new StubController(), "table"), Does.Contain("Name: Bear; Price: 5.00"));
    }

    private static string Run(ViewType type, IController controller, params string[] lines)
    {
        using var input = new StringReader(string.Join(Environment.NewLine, lines));
        using var output = new StringWriter();
        new ViewFactory(new StubControllerFactory(controller), Info, input, output).Create(type).Run();
        return output.ToString();
    }

    private sealed class StubController : IController
    {
        public List<string?> Inputs { get; } = [];

        public Response Execute(string? input)
        {
            Inputs.Add(input);
            return input switch
            {
                "exit" => Response.Exit("Bye"),
                "fail" => Response.Failure("it failed"),
                "table" => Response.Success("Done", CreateTable()),
                _ => Response.Success($"{input} executed")
            };
        }

        private static ResponseTable CreateTable() => new(
            [new TableColumn("Name"), new TableColumn("Price", IsNumeric: true)],
            [["Bear", "5.00"], ["Fox", "10.00"]]);
    }

    private sealed class StubControllerFactory : IControllerFactory
    {
        private readonly IController _controller;

        public StubControllerFactory(IController controller)
        {
            _controller = controller;
        }

        public IController Create() => _controller;
    }
}
