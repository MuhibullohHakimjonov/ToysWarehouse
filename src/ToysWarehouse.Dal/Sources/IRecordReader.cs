namespace ToysWarehouse.Dal.Sources;

/// <summary>Reads raw records from text in a particular format.</summary>
public interface IRecordReader
{
    /// <exception cref="FormatException">The text does not follow the format.</exception>
    IReadOnlyList<ToyRecord> Read(TextReader reader);
}
