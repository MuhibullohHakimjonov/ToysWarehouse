namespace ToysWarehouse.Controller.Commands;

/// <summary>Shows the menu or detailed help for one command.</summary>
public sealed class HelpCommand : ICommand
{
    private readonly ICommandProvider _commandProvider;
    private readonly IReadOnlyCollection<ICommand> _commands;

    public HelpCommand(ICommandProvider commandProvider, IReadOnlyCollection<ICommand> commands)
    {
        ArgumentNullException.ThrowIfNull(commandProvider);
        ArgumentNullException.ThrowIfNull(commands);
        _commandProvider = commandProvider;
        _commands = commands;
    }

    public string Name => "help";

    public CommandHelp Help { get; } = new(
        "help [command]",
        "Show this menu or details of one command",
        "Example: help find");

    public Response Execute(Request request) =>
        request.Parameters.Count == 0 ? CreateMenu() : Describe(_commandProvider.GetCommand(request.Parameters[0]));

    private Response CreateMenu()
    {
        List<IReadOnlyList<string>> rows = _commands
            .Select(command => new[] { command.Help.Usage, command.Help.Description })
            .ToList<IReadOnlyList<string>>();
        var table = new ResponseTable([new TableColumn("Command"), new TableColumn("Description")], rows);
        return Response.Success("Type \"help find\" to see all search parameters.", table);
    }

    private static Response Describe(ICommand command)
    {
        IEnumerable<string> lines =
            new[] { $"Usage: {command.Help.Usage}", $"{command.Help.Description}." }.Concat(command.Help.Notes);
        return Response.Success(string.Join(Environment.NewLine, lines));
    }
}
