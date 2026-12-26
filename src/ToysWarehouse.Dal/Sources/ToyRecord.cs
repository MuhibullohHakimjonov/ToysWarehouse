using System.Globalization;

namespace ToysWarehouse.Dal.Sources;

/// <summary>One raw record: named text fields plus its position in the file for error messages.</summary>
public sealed class ToyRecord
{
    private readonly IReadOnlyDictionary<string, string> _fields;

    public ToyRecord(string location, IReadOnlyDictionary<string, string> fields)
    {
        Location = location;
        _fields = fields;
    }

    public string Location { get; }

    public string GetString(string field) =>
        _fields.TryGetValue(field, out string? value)
            ? value
            : throw new FormatException($"field \"{field}\" is missing");

    public int GetInt(string field)
    {
        string text = GetString(field);
        return int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int value)
            ? value
            : throw new FormatException($"field \"{field}\" must be a whole number, but was \"{text}\"");
    }

    public decimal GetDecimal(string field)
    {
        const NumberStyles style = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
        string text = GetString(field);
        return decimal.TryParse(text, style, CultureInfo.InvariantCulture, out decimal value)
            ? value
            : throw new FormatException($"field \"{field}\" must be a number, but was \"{text}\"");
    }
}
