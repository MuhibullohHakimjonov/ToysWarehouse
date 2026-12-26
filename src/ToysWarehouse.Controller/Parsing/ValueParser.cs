using System.Globalization;
using ToysWarehouse.Domain.Criteria;
using ToysWarehouse.Domain.Entities;
using ToysWarehouse.Service;

namespace ToysWarehouse.Controller.Parsing;

/// <summary>Converts parameter text into typed values and explains what is wrong when it cannot.</summary>
internal static class ValueParser
{
    private const char RangeSeparator = ';';
    private const char AlternativeSeparator = '|';
    private const char DirectionSeparator = ':';

    public static int ParseInt(string text, string name) =>
        int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int value)
            ? value
            : throw new CommandException($"{name} must be a whole number, but was \"{text}\".");

    public static decimal ParseDecimal(string text, string name)
    {
        const NumberStyles style = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
        return decimal.TryParse(text, style, CultureInfo.InvariantCulture, out decimal value)
            ? value
            : throw new CommandException($"{name} must be a number such as 19.99, but was \"{text}\".");
    }

    public static bool ParseYesNo(string text, string name) => text.ToLowerInvariant() switch
    {
        "yes" => true,
        "no" => false,
        _ => throw new CommandException($"{name} must be yes or no, but was \"{text}\".")
    };

    public static IReadOnlyList<string> ParseAlternatives(string text, string name)
    {
        const StringSplitOptions options = StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries;
        string[] values = text.Split(AlternativeSeparator, options);
        return values.Length > 0 ? values : throw new CommandException($"{name} must not be empty.");
    }

    /// <summary>Parses "min;max". Either bound may be omitted, but not both.</summary>
    public static Range<T> ParseRange<T>(string text, string name, Func<string, string, T> parseBound)
        where T : struct, IComparable<T>
    {
        string[] bounds = text.Split(RangeSeparator, StringSplitOptions.TrimEntries);
        if (bounds.Length != 2 || bounds.All(string.IsNullOrEmpty))
        {
            throw new CommandException($"{name} must be a range such as 10;50, 10; or ;50, but was \"{text}\".");
        }

        return CreateRange(ParseOptional(bounds[0]), ParseOptional(bounds[1]), name);

        T? ParseOptional(string bound) => bound.Length == 0 ? null : parseBound(bound, name);
    }

    public static Range<T> CreateRange<T>(T? min, T? max, string name) where T : struct, IComparable<T>
    {
        try
        {
            return new Range<T>(min, max);
        }
        catch (ArgumentException exception)
        {
            throw new CommandException($"Invalid {name} range. {exception.Message}", exception);
        }
    }

    public static SortOrder ParseSortOrder(string text)
    {
        string[] parts = text.Split(DirectionSeparator);
        string direction = parts.Length > 1 ? parts[1].ToLowerInvariant() : "asc";
        if (parts.Length > 2 || direction is not ("asc" or "desc"))
        {
            throw new CommandException($"Sort order must look like price or price:desc, but was \"{text}\".");
        }

        return new SortOrder(ParseName<SortField>(parts[0], "sort field"), direction == "desc");
    }

    /// <summary>Parses a category in singular or plural form.</summary>
    public static ToyCategory ParseCategory(string text) =>
        TryParseName(text, out ToyCategory category) || TryParseName(text.TrimEnd('s', 'S'), out category)
            ? category
            : throw UnknownName<ToyCategory>(text, "category");

    private static T ParseName<T>(string text, string kind) where T : struct, Enum =>
        TryParseName(text, out T value) ? value : throw UnknownName<T>(text, kind);

    /// <summary>Unlike Enum.TryParse, does not accept numbers.</summary>
    private static bool TryParseName<T>(string text, out T value) where T : struct, Enum
    {
        foreach (T candidate in Enum.GetValues<T>())
        {
            if (candidate.ToString().Equals(text, StringComparison.OrdinalIgnoreCase))
            {
                value = candidate;
                return true;
            }
        }

        value = default;
        return false;
    }

    private static CommandException UnknownName<T>(string text, string kind) where T : struct, Enum
    {
        string allowed = string.Join(", ", Enum.GetNames<T>()).ToLowerInvariant();
        return new CommandException($"Unknown {kind} \"{text}\". Use one of: {allowed}.");
    }
}
