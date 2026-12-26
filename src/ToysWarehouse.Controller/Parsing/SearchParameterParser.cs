using ToysWarehouse.Service;

namespace ToysWarehouse.Controller.Parsing;

/// <summary>Builds search criteria from words such as "robots price=10;50 sort=price:desc".</summary>
internal static class SearchParameterParser
{
    private const char ValueSeparator = '=';
    private const string AllCategories = "all";
    private const string SortParameter = "sort";

    private static readonly Dictionary<string, Func<SearchCriteria, string, SearchCriteria>> Setters =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["name"] = (criteria, text) =>
                criteria with { Names = ValueParser.ParseAlternatives(text, "name") },
            ["manufacturer"] = (criteria, text) =>
                criteria with { Manufacturers = ValueParser.ParseAlternatives(text, "manufacturer") },
            ["exclude"] = (criteria, text) =>
                criteria with { Excluded = ValueParser.ParseAlternatives(text, "exclude") },
            ["price"] = (criteria, text) =>
                criteria with { Price = ValueParser.ParseRange(text, "price", ValueParser.ParseDecimal) },
            ["quantity"] = (criteria, text) =>
                criteria with { Quantity = ValueParser.ParseRange(text, "quantity", ValueParser.ParseInt) },
            ["age"] = (criteria, text) =>
                criteria with { ChildAge = ValueParser.ParseInt(text, "age") },
            ["instock"] = (criteria, text) =>
                criteria with { IsInStock = ValueParser.ParseYesNo(text, "instock") },
            ["battery"] = (criteria, text) =>
                criteria with { IsBatteryPowered = ValueParser.ParseYesNo(text, "battery") }
        };

    public static (SearchCriteria Criteria, SortOrder SortOrder) Parse(IReadOnlyList<string> words)
    {
        var criteria = new SearchCriteria();
        SortOrder sortOrder = SortOrder.Default;
        var usedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        for (int i = 0; i < words.Count; i++)
        {
            if (i == 0 && !words[i].Contains(ValueSeparator))
            {
                criteria = SetCategory(criteria, words[i]);
                continue;
            }

            (string name, string value) = SplitParameter(words[i]);
            if (!usedNames.Add(name))
            {
                throw new CommandException($"Parameter \"{name}\" is given more than once.");
            }

            if (name.Equals(SortParameter, StringComparison.OrdinalIgnoreCase))
            {
                sortOrder = ValueParser.ParseSortOrder(value);
            }
            else
            {
                criteria = FindSetter(name)(criteria, value);
            }
        }

        return (criteria, sortOrder);
    }

    private static SearchCriteria SetCategory(SearchCriteria criteria, string word)
    {
        if (word.Equals(AllCategories, StringComparison.OrdinalIgnoreCase))
        {
            return criteria;
        }

        try
        {
            return criteria with { Category = ValueParser.ParseCategory(word) };
        }
        catch (CommandException exception)
        {
            throw new CommandException($"{exception.Message} To search by name, use name=TEXT.", exception);
        }
    }

    private static (string Name, string Value) SplitParameter(string word)
    {
        string[] parts = word.Split(ValueSeparator, 2);
        return parts.Length == 2
            ? (parts[0], parts[1])
            : throw new CommandException($"\"{word}\" is not a parameter. Parameters look like name=bear.");
    }

    private static Func<SearchCriteria, string, SearchCriteria> FindSetter(string name) =>
        Setters.TryGetValue(name, out Func<SearchCriteria, string, SearchCriteria>? setter)
            ? setter
            : throw new CommandException(
                $"Unknown parameter \"{name}\". Use one of: {string.Join(", ", Setters.Keys)}, {SortParameter}.");
}
