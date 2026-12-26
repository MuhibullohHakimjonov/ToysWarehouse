namespace ToysWarehouse.Controller;

/// <summary>A user request: the command name and its parameters.</summary>
public sealed class Request
{
    public Request(string? commandName, IReadOnlyList<string>? parameters = null)
    {
        CommandName = commandName ?? string.Empty;
        Parameters = parameters ?? [];
    }

    public string CommandName { get; }

    public IReadOnlyList<string> Parameters { get; }
}
