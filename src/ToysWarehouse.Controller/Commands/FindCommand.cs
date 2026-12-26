using ToysWarehouse.Controller.Parsing;
using ToysWarehouse.Service;

namespace ToysWarehouse.Controller.Commands;

/// <summary>Searches the inventory by any combination of parameters.</summary>
public sealed class FindCommand : ICommand
{
    private readonly IToyService _service;

    public FindCommand(IToyService service)
    {
        ArgumentNullException.ThrowIfNull(service);
        _service = service;
    }

    public string Name => "find";

    public CommandHelp Help { get; } = new(
        "find [category] [parameter=value ...]",
        "Search by any combination of parameters",
        "Categories: all, plush, construction, boardgame, vehicle, robot.",
        "name=TEXT          name contains the text; use A|B for \"A or B\"",
        "manufacturer=TEXT  manufacturer contains the text; use A|B for \"A or B\"",
        "exclude=TEXT       leave out products whose name or manufacturer contains the text",
        "price=MIN;MAX      price range; either bound can be omitted",
        "quantity=MIN;MAX   quantity range; either bound can be omitted",
        "age=N              suitable for a child of this age",
        "instock=yes|no     available or sold out",
        "battery=yes|no     needs batteries or not",
        "sort=FIELD[:desc]  id, name, category, manufacturer, price, quantity or age",
        "Example: find robots price=20;80 instock=yes sort=price",
        "Example: find name=\"polar bear\"|fox");

    public Response Execute(Request request)
    {
        if (request.Parameters.Count == 0)
        {
            throw new CommandException(
                $"Enter a category or at least one parameter. Usage: {Help.Usage}. Type \"help find\" for details.");
        }

        (SearchCriteria criteria, SortOrder sortOrder) = SearchParameterParser.Parse(request.Parameters);
        return ToyListResponse.Create(_service.Search(criteria, sortOrder));
    }
}
