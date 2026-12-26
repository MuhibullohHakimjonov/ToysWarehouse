using System.Text;

namespace ToysWarehouse.Controller.Parsing;

/// <summary>Splits a command line into words. Quotes keep words with spaces together.</summary>
public static class RequestParser
{
    private const char Quote = '"';

    public static Request Parse(string? input)
    {
        List<string> words = SplitIntoWords(input ?? string.Empty);
        return words.Count == 0
            ? new Request(string.Empty)
            : new Request(words[0].ToLowerInvariant(), words.Skip(1).ToList());
    }

    private static List<string> SplitIntoWords(string input)
    {
        var words = new List<string>();
        var word = new StringBuilder();
        bool isQuoted = false;

        foreach (char symbol in input)
        {
            if (symbol == Quote)
            {
                isQuoted = !isQuoted;
            }
            else if (char.IsWhiteSpace(symbol) && !isQuoted)
            {
                AddWord(words, word);
            }
            else
            {
                word.Append(symbol);
            }
        }

        if (isQuoted)
        {
            throw new CommandException("A closing quote is missing.");
        }

        AddWord(words, word);
        return words;
    }

    private static void AddWord(List<string> words, StringBuilder word)
    {
        if (word.Length > 0)
        {
            words.Add(word.ToString());
            word.Clear();
        }
    }
}
