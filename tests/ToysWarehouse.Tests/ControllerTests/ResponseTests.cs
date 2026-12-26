using NUnit.Framework;
using ToysWarehouse.Controller;

namespace ToysWarehouse.Tests.ControllerTests;

[TestFixture]
public class ResponseTests
{
    [Test]
    public void Success_WithTable_KeepsMessageAndTable()
    {
        var table = new ResponseTable([new TableColumn("Name")], [["Bear"]]);

        Response response = Response.Success("Done", table);

        Assert.That(response.IsSuccess, Is.True);
        Assert.That(response.IsExit, Is.False);
        Assert.That(response.Message, Is.EqualTo("Done"));
        Assert.That(response.Table, Is.SameAs(table));
    }

    [Test]
    public void Failure_IsNotSuccess()
    {
        Response response = Response.Failure("Oops");

        Assert.That(response.IsSuccess, Is.False);
        Assert.That(response.Message, Is.EqualTo("Oops"));
        Assert.That(response.Table, Is.Null);
    }

    [Test]
    public void Exit_AsksToStop()
    {
        Assert.That(Response.Exit("Bye").IsExit, Is.True);
    }
}
