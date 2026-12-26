namespace ToysWarehouse.Controller.Commands;

public sealed class ExitCommand : ICommand
{
    public string Name => "exit";

    public CommandHelp Help { get; } = new("exit", "Close the application");

    public Response Execute(Request request) => Response.Exit("Goodbye!");
}
