using NUnit.Framework;
using ToysWarehouse.Dal;
using ToysWarehouse.Dal.Mappers;
using ToysWarehouse.Dal.Sources;
using ToysWarehouse.Domain.Entities;
using ToysWarehouse.Tests.TestSupport;

namespace ToysWarehouse.Tests.DalTests;

[TestFixture]
public class FileToySourceTests
{
    private const string FileName = "plush.csv";
    private const string Header = "id;name;manufacturer;price;quantity;minimumAge;material;heightCm";
    private const string ValidLine = "1;Bear;SoftPaws;19.99;5;3;cotton;30";

    private TemporaryDirectory _directory = null!;

    [SetUp]
    public void SetUp() => _directory = new TemporaryDirectory();

    [TearDown]
    public void TearDown() => _directory.Dispose();

    [Test]
    public void Load_ValidFile_ReturnsToys()
    {
        IReadOnlyList<PlushToy> toys = CreateSource(Header, ValidLine).Load();

        Assert.That(toys.Count, Is.EqualTo(1));
        Assert.That(toys[0].Name, Is.EqualTo("Bear"));
        Assert.That(toys[0].Price, Is.EqualTo(19.99m));
        Assert.That(toys[0].MinimumAge, Is.EqualTo(3));
        Assert.That(toys[0].HeightCm, Is.EqualTo(30));
    }

    [Test]
    public void Load_CalledTwice_ReleasesFileAndReadsItAgain()
    {
        FileToySource<PlushToy> source = CreateSource(Header, ValidLine);
        source.Load();

        _directory.Write(FileName, Header);

        Assert.That(source.Load().Count, Is.EqualTo(0));
    }

    [Test]
    public void Load_MissingFile_ThrowsDaoException()
    {
        var source = new FileToySource<PlushToy>(
            _directory.GetPath("missing.csv"), new CsvRecordReader(), new PlushToyMapper());

        var exception = Assert.Throws<DaoException>(() => source.Load());

        Assert.That(exception!.Message, Does.Contain("missing.csv"));
        Assert.That(exception.InnerException, Is.InstanceOf<IOException>());
    }

    [TestCase("2;Fox;CozyFriends;abc;5;3;cotton;30", "price")]
    [TestCase("2;Fox;CozyFriends;-1;5;3;cotton;30", "Price")]
    [TestCase("2;;CozyFriends;10;5;3;cotton;30", "Name")]
    [TestCase("2;Fox;CozyFriends;10", "expected 8 fields")]
    public void Load_MalformedLine_ThrowsDaoExceptionWithLocation(string line, string expectedDetail)
    {
        FileToySource<PlushToy> source = CreateSource(Header, ValidLine, line);

        var exception = Assert.Throws<DaoException>(() => source.Load());

        Assert.That(exception!.Message, Does.Contain("line 3"));
        Assert.That(exception.Message, Does.Contain(expectedDetail));
    }

    [Test]
    public void Load_DuplicateId_ThrowsDaoException()
    {
        FileToySource<PlushToy> source = CreateSource(Header, ValidLine, ValidLine);

        var exception = Assert.Throws<DaoException>(() => source.Load());

        Assert.That(exception!.Message, Does.Contain("duplicate ID 1"));
    }

    private FileToySource<PlushToy> CreateSource(params string[] lines) =>
        new(_directory.Write(FileName, lines), new CsvRecordReader(), new PlushToyMapper());
}
