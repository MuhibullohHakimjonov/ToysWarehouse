using ToysWarehouse.Dal;
using ToysWarehouse.Domain.Entities;
using ToysWarehouse.View;

namespace ToysWarehouse.Main.Config;

/// <summary>Reads settings from a properties file made of "key=value" lines.</summary>
public sealed class ConfigurationManager
{
    private const char CommentMark = '#';
    private const char ValueSeparator = '=';

    private readonly string _directory;
    private readonly Dictionary<string, string> _properties;

    private ConfigurationManager(string directory, Dictionary<string, string> properties)
    {
        _directory = directory;
        _properties = properties;
    }

    /// <summary>Loads the settings. File names inside them are relative to the properties file.</summary>
    /// <exception cref="ConfigurationException">The file is missing or a setting is invalid.</exception>
    public static AppConfiguration Load(string path)
    {
        string directory = Path.GetDirectoryName(Path.GetFullPath(path)) ?? string.Empty;
        return new ConfigurationManager(directory, ParseLines(ReadLines(path))).CreateConfiguration();
    }

    private static string[] ReadLines(string path)
    {
        try
        {
            return File.ReadAllLines(path);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new ConfigurationException($"Cannot read the settings: {exception.Message}", exception);
        }
    }

    private static Dictionary<string, string> ParseLines(string[] lines)
    {
        var properties = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (string line in lines.Select(line => line.Trim()))
        {
            if (line.Length == 0 || line[0] == CommentMark)
            {
                continue;
            }

            string[] parts = line.Split(ValueSeparator, 2, StringSplitOptions.TrimEntries);
            if (parts.Length != 2)
            {
                throw new ConfigurationException($"Invalid line in the settings: \"{line}\".");
            }

            properties[parts[0]] = parts[1];
        }

        return properties;
    }

    private AppConfiguration CreateConfiguration()
    {
        var info = new ApplicationInfo(
            GetString("app.name"),
            GetString("app.version"),
            GetString("app.created"),
            GetString("developer.name"),
            GetString("developer.email"));
        var dao = new DaoSettings(
            Enum.GetValues<ToyCategory>().ToDictionary(category => category, GetSourcePath),
            GetBoolean("cache"));
        string? logFile = GetBoolean("log") ? GetPath("log.file") : null;

        return new AppConfiguration(info, GetViewType("view"), dao, logFile);
    }

    private string GetString(string key) =>
        _properties.TryGetValue(key, out string? value) && value.Length > 0
            ? value
            : throw new ConfigurationException($"Setting \"{key}\" is missing.");

    private bool GetBoolean(string key) => bool.TryParse(GetString(key), out bool value)
        ? value
        : throw new ConfigurationException($"Setting \"{key}\" must be true or false.");

    private ViewType GetViewType(string key) =>
        Enum.TryParse(GetString(key), ignoreCase: true, out ViewType type) && Enum.IsDefined(type)
            ? type
            : throw new ConfigurationException(
                $"Setting \"{key}\" must be one of: {string.Join(", ", Enum.GetNames<ViewType>())}.");

    private string GetSourcePath(ToyCategory category) =>
        GetPath($"source.{category.ToString().ToLowerInvariant()}");

    private string GetPath(string key) => Path.Combine(_directory, GetString(key));
}
