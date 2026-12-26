using System.Text.Json;

namespace ToysWarehouse.Dal.Sources;

/// <summary>Reads a JSON array of flat objects.</summary>
public sealed class JsonRecordReader : IRecordReader
{
    public IReadOnlyList<ToyRecord> Read(TextReader reader)
    {
        try
        {
            using JsonDocument document = JsonDocument.Parse(reader.ReadToEnd());
            if (document.RootElement.ValueKind != JsonValueKind.Array)
            {
                throw new FormatException("the JSON document must be an array");
            }

            return document.RootElement.EnumerateArray().Select(ParseItem).ToList();
        }
        catch (JsonException exception)
        {
            throw new FormatException($"invalid JSON: {exception.Message}", exception);
        }
    }

    private static ToyRecord ParseItem(JsonElement item, int index)
    {
        string location = $"item {index + 1}";
        if (item.ValueKind != JsonValueKind.Object)
        {
            throw new FormatException($"{location}: expected a JSON object");
        }

        var fields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (JsonProperty property in item.EnumerateObject())
        {
            fields[property.Name] = property.Value.ToString();
        }

        return new ToyRecord(location, fields);
    }
}
