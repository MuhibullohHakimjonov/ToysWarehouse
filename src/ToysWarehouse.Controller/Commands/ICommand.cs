namespace ToysWarehouse.Controller.Commands;

/// <summary>One user operation.</summary>
public interface ICommand
{
    string Name { get; }

    CommandHelp Help { get; }

    /// <exception cref="CommandException">The parameters are invalid.</exception>
    Response Execute(Request request);
}
