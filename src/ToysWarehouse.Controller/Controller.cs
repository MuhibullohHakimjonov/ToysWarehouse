using ToysWarehouse.Controller.Commands;
using ToysWarehouse.Controller.Parsing;
using ToysWarehouse.Service;

namespace ToysWarehouse.Controller;

public sealed class Controller : IController
{
    private readonly ICommandProvider _commandProvider;

    public Controller(ICommandProvider commandProvider)
    {
        ArgumentNullException.ThrowIfNull(commandProvider);
        _commandProvider = commandProvider;
    }

    public Response Execute(string? input)
    {
        try
        {
            Request request = RequestParser.Parse(input);
            return _commandProvider.GetCommand(request.CommandName).Execute(request);
        }
        catch (Exception exception) when (exception is CommandException or ServiceException)
        {
            return Response.Failure(exception.Message);
        }
    }
}
