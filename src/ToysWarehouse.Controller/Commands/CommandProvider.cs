using ToysWarehouse.Service;

namespace ToysWarehouse.Controller.Commands;

/// <summary>Maps command names to commands. A new command only has to be added to the list here.</summary>
public sealed class CommandProvider : ICommandProvider
{
    private readonly Dictionary<string, ICommand> _commands;

    public CommandProvider(IToyService service)
    {
        ArgumentNullException.ThrowIfNull(service);

        List<ICommand> commands =
        [
            new ListCommand(service),
            new FindCommand(service),
            new PriceCommand(service),
            new ShowCommand(service),
            new StatisticsCommand(service),
            new RefreshCommand(service)
        ];
        commands.Add(new HelpCommand(this, commands));
        commands.Add(new ExitCommand());
        _commands = commands.ToDictionary(command => command.Name, StringComparer.OrdinalIgnoreCase);
    }

    public ICommand GetCommand(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new CommandException("Please enter a command. Type \"help\" to see the menu.");
        }

        return _commands.TryGetValue(name, out ICommand? command)
            ? command
            : throw new CommandException($"Unknown command \"{name}\". Type \"help\" to see the menu.");
    }
}
