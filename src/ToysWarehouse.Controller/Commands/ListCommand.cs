using ToysWarehouse.Controller.Parsing;
using ToysWarehouse.Service;

namespace ToysWarehouse.Controller.Commands;

/// <summary>Shows the whole inventory in the selected order.</summary>
public sealed class ListCommand : ICommand
{
    private readonly IToyService _service;

    public ListCommand(IToyService service)
    {
        ArgumentNullException.ThrowIfNull(service);
        _service = service;
    }

    public string Name => "list";

    public CommandHelp Help { get; } = new(
        "list [field[:desc]]",
        "Show all products, sorted by ID or by the given field",
        "Fields: id, name, category, manufacturer, price, quantity, age.",
        "Example: list price:desc");

    public Response Execute(Request request)
    {
        if (request.Parameters.Count > 1)
        {
            throw new CommandException($"Too many parameters. Usage: {Help.Usage}");
        }

        SortOrder sortOrder = request.Parameters.Count == 0
            ? SortOrder.Default
            : ValueParser.ParseSortOrder(request.Parameters[0]);
        return ToyListResponse.Create(_service.Search(new SearchCriteria(), sortOrder));
    }
}
