using ToysWarehouse.Service;

namespace ToysWarehouse.Controller.Commands;

/// <summary>Reads the data files again without restarting the application.</summary>
public sealed class RefreshCommand : ICommand
{
    private readonly IToyService _service;

    public RefreshCommand(IToyService service)
    {
        ArgumentNullException.ThrowIfNull(service);
        _service = service;
    }

    public string Name => "refresh";

    public CommandHelp Help { get; } = new("refresh", "Reload the inventory after the data files change");

    public Response Execute(Request request) =>
        Response.Success($"The inventory was reloaded. Products: {_service.Refresh()}.");
}
