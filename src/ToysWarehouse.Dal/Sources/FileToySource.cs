using ToysWarehouse.Dal.Mappers;
using ToysWarehouse.Domain.Entities;

namespace ToysWarehouse.Dal.Sources;

/// <summary>Loads toys from a text file on every call.</summary>
public sealed class FileToySource<T> : IToySource<T> where T : Toy
{
    private readonly string _path;
    private readonly IRecordReader _reader;
    private readonly IToyMapper<T> _mapper;

    public FileToySource(string path, IRecordReader reader, IToyMapper<T> mapper)
    {
        _path = path;
        _reader = reader;
        _mapper = mapper;
    }

    public IReadOnlyList<T> Load()
    {
        List<T> toys = ReadRecords().Select(MapRecord).ToList();
        EnsureUniqueIds(toys);
        return toys;
    }

    public void Refresh()
    {
        // Nothing is kept in memory, so the next Load reads the file anyway.
    }

    private IReadOnlyList<ToyRecord> ReadRecords()
    {
        try
        {
            using var reader = new StreamReader(_path);
            return _reader.Read(reader);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new DaoException($"Cannot read data file \"{FileName}\": {exception.Message}", exception);
        }
        catch (FormatException exception)
        {
            throw Malformed(exception.Message, exception);
        }
    }

    private T MapRecord(ToyRecord record)
    {
        try
        {
            return _mapper.Map(record);
        }
        catch (Exception exception)
            when (exception is FormatException or ArgumentException or InvalidOperationException)
        {
            throw Malformed($"{record.Location}: {exception.Message}", exception);
        }
    }

    private void EnsureUniqueIds(IEnumerable<T> toys)
    {
        var ids = new HashSet<int>();
        foreach (T toy in toys)
        {
            if (!ids.Add(toy.Id))
            {
                throw new DaoException($"Data file \"{FileName}\" contains duplicate ID {toy.Id}.");
            }
        }
    }

    private string FileName => Path.GetFileName(_path);

    private DaoException Malformed(string details, Exception cause) =>
        new($"Data file \"{FileName}\" is malformed: {details.TrimEnd('.')}.", cause);
}
