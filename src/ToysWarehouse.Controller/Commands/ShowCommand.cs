using System.Globalization;
using ToysWarehouse.Controller.Parsing;
using ToysWarehouse.Service;

namespace ToysWarehouse.Controller.Commands;

/// <summary>Shows every detail of one product.</summary>
public sealed class ShowCommand : ICommand
{
    private readonly IToyService _service;

    public ShowCommand(IToyService service)
    {
        ArgumentNullException.ThrowIfNull(service);
        _service = service;
    }

    public string Name => "show";

    public CommandHelp Help { get; } = new(
        "show ID",
        "Show all details of one product",
        "Example: show 101");

    public Response Execute(Request request)
    {
        if (request.Parameters.Count != 1)
        {
            throw new CommandException($"One product ID is required. Usage: {Help.Usage}");
        }

        int id = ValueParser.ParseInt(request.Parameters[0], "ID");
        ToyDto? toy = _service.FindById(id);
        return toy is null
            ? Response.Success($"No product with ID {id} was found.")
            : Response.Success($"Details of product {id}.", CreateTable(toy));
    }

    private static ResponseTable CreateTable(ToyDto toy)
    {
        List<IReadOnlyList<string>> rows =
        [
            ["Name", toy.Name],
            ["Category", toy.Category.ToString()],
            ["Manufacturer", toy.Manufacturer],
            ["Price, USD", toy.Price.ToString("F2", CultureInfo.InvariantCulture)],
            ["Quantity", toy.Quantity.ToString(CultureInfo.InvariantCulture)],
            ["Age", $"{toy.MinimumAge}+"]
        ];
        rows.AddRange(toy.Attributes.Select(attribute => new[] { attribute.Name, attribute.Value }));
        return new ResponseTable([new TableColumn("Detail"), new TableColumn("Value")], rows);
    }
}
