namespace ToysWarehouse.Controller;

/// <summary>Signals that the user entered a command incorrectly.</summary>
public class CommandException : Exception
{
    public CommandException(string message) : base(message)
    {
    }

    public CommandException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
