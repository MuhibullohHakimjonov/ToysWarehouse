using NUnit.Framework;
using ToysWarehouse.Controller;
using ToysWarehouse.Controller.Parsing;

namespace ToysWarehouse.Tests.ControllerTests;

[TestFixture]
public class RequestParserTests
{
    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void Parse_BlankInput_ReturnsEmptyRequest(string? input)
    {
        Request request = RequestParser.Parse(input);

        Assert.That(request.CommandName, Is.Empty);
        Assert.That(request.Parameters, Is.Empty);
    }

    [TestCase("exit", "exit", new string[0])]
    [TestCase("EXIT", "exit", new string[0])]
    [TestCase("  find   plush  ", "find", new[] { "plush" })]
    [TestCase("price 10 20", "price", new[] { "10", "20" })]
    [TestCase("find name=\"Polar Bear\" age=3", "find", new[] { "name=Polar Bear", "age=3" })]
    public void Parse_Words_SplitsCommandAndParameters(string input, string commandName, string[] parameters)
    {
        Request request = RequestParser.Parse(input);

        Assert.That(request.CommandName, Is.EqualTo(commandName));
        Assert.That(request.Parameters, Is.EqualTo(parameters));
    }

    [Test]
    public void Parse_QuoteNotClosed_Throws()
    {
        Assert.Throws<CommandException>(() => RequestParser.Parse("find name=\"bear"));
    }

    [Test]
    public void RequestConstructor_NullValues_BecomeEmpty()
    {
        var request = new Request(null);

        Assert.That(request.CommandName, Is.Empty);
        Assert.That(request.Parameters, Is.Empty);
    }
}
