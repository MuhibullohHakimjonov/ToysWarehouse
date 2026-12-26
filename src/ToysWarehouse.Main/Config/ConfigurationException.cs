namespace ToysWarehouse.Main.Config;

/// <summary>Signals that the application settings are missing or invalid.</summary>
public class ConfigurationException : Exception
{
    public ConfigurationException(string message) : base(message)
    {
    }

    public ConfigurationException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
