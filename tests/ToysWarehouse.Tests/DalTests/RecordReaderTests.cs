using NUnit.Framework;
using ToysWarehouse.Dal;
using ToysWarehouse.Dal.Sources;

namespace ToysWarehouse.Tests.DalTests;

[TestFixture]
public class RecordReaderTests
{
    [Test]
    public void ReadCsv_ValidText_ReturnsRecordsAndSkipsBlankLines()
    {
        IReadOnlyList<ToyRecord> records = Read(new CsvRecordReader(), "id;name\n1; Bear \n\n2;Fox\n");

        Assert.That(records.Count, Is.EqualTo(2));
        Assert.That(records[0].GetInt("ID"), Is.EqualTo(1));
        Assert.That(records[0].GetString("name"), Is.EqualTo("Bear"));
        Assert.That(records[1].Location, Is.EqualTo("line 4"));
    }

    [Test]
    public void ReadCsv_WrongFieldCount_ThrowsWithLineNumber()
    {
        var exception = Assert.Throws<FormatException>(() => Read(new CsvRecordReader(), "id;name\n1"));

        Assert.That(exception!.Message, Does.Contain("line 2"));
    }

    [Test]
    public void ReadCsv_EmptyText_Throws()
    {
        Assert.Throws<FormatException>(() => Read(new CsvRecordReader(), string.Empty));
    }

    [Test]
    public void ReadJson_ValidText_ReturnsRecords()
    {
        IReadOnlyList<ToyRecord> records =
            Read(new JsonRecordReader(), "[{\"id\": 1, \"name\": \"Bear\", \"price\": 10.50}]");

        Assert.That(records.Count, Is.EqualTo(1));
        Assert.That(records[0].GetString("name"), Is.EqualTo("Bear"));
        Assert.That(records[0].GetDecimal("price"), Is.EqualTo(10.50m));
    }

    [TestCase("{\"id\": 1}")]
    [TestCase("[1, 2]")]
    [TestCase("[{\"id\": ")]
    public void ReadJson_InvalidText_Throws(string text)
    {
        Assert.Throws<FormatException>(() => Read(new JsonRecordReader(), text));
    }

    [Test]
    public void GetField_MissingOrInvalid_Throws()
    {
        ToyRecord record = Read(new CsvRecordReader(), "id;price\nabc;1,5")[0];

        Assert.Throws<FormatException>(() => record.GetString("name"));
        Assert.Throws<FormatException>(() => record.GetInt("id"));
        Assert.Throws<FormatException>(() => record.GetDecimal("price"));
    }

    [Test]
    public void CreateReader_ExtensionSelectsFormat()
    {
        Assert.That(RecordReaderFactory.Create("toys.csv"), Is.InstanceOf<CsvRecordReader>());
        Assert.That(RecordReaderFactory.Create("toys.JSON"), Is.InstanceOf<JsonRecordReader>());
        Assert.Throws<DaoException>(() => RecordReaderFactory.Create("toys.xml"));
    }

    private static IReadOnlyList<ToyRecord> Read(IRecordReader reader, string text) =>
        reader.Read(new StringReader(text));
}
