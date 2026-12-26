namespace ToysWarehouse.Dal.Sources;

/// <summary>Reads semicolon-separated text whose first line contains the field names.</summary>
public sealed class CsvRecordReader : IRecordReader
{
    private const char Separator = ';';

    public IReadOnlyList<ToyRecord> Read(TextReader reader)
    {
        string header = reader.ReadLine() ?? throw new FormatException("the header line is missing");
        string[] names = Split(header);
        var records = new List<ToyRecord>();

        int lineNumber = 1;
        while (reader.ReadLine() is { } line)
        {
            lineNumber++;
            if (!string.IsNullOrWhiteSpace(line))
            {
                records.Add(ParseLine(names, line, lineNumber));
            }
        }

        return records;
    }

    private static ToyRecord ParseLine(string[] names, string line, int lineNumber)
    {
        string location = $"line {lineNumber}";
        string[] values = Split(line);
        if (values.Length != names.Length)
        {
            throw new FormatException($"{location}: expected {names.Length} fields, but found {values.Length}");
        }

        var fields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < names.Length; i++)
        {
            fields[names[i]] = values[i];
        }

        return new ToyRecord(location, fields);
    }

    private static string[] Split(string line) => line.Split(Separator, StringSplitOptions.TrimEntries);
}
