namespace ToysWarehouse.Dal.Sources;

/// <summary>Chooses a reader by file extension.</summary>
public static class RecordReaderFactory
{
    public static IRecordReader Create(string path) => Path.GetExtension(path).ToLowerInvariant() switch
    {
        ".csv" => new CsvRecordReader(),
        ".json" => new JsonRecordReader(),
        string extension => throw new DaoException($"Data format \"{extension}\" is not supported: {path}.")
    };
}
