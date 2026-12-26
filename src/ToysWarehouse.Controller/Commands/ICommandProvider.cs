namespace ToysWarehouse.Controller.Commands;

public interface ICommandProvider
{
    /// <exception cref="CommandException">There is no such command.</exception>
    ICommand GetCommand(string name);
}
