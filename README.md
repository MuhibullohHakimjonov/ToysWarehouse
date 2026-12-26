# Toys Warehouse Search System

A C# console application for searching the inventory of a toy warehouse. ITPU course project.

It uses only the .NET base class library. NUnit is used for the tests.

## Run

Requires the .NET 8 SDK or later.

```
dotnet run --project src/ToysWarehouse.Main
dotnet test
```

## Commands

| Command | What it does |
| --- | --- |
| `list [field[:desc]]` | Show all products in the selected order |
| `find [category] [parameter=value ...]` | Search by any combination of parameters |
| `price MIN MAX` | Quick search by price, cheapest first |
| `show ID` | Show all details of one product |
| `stats` | Show stock totals by category |
| `refresh` | Reload the inventory after the data files change |
| `help [command]` | Show the menu or details of one command |
| `exit` | Close the application |

Examples:

```
list price:desc
find robots price=20;80 instock=yes sort=price
find name=bear|fox
find name="polar bear"
find age=3 battery=no exclude=dragon
show 304
```

Type `help find` in the application to see every search parameter.

## Architecture

```
Main ──> View ──> Controller ──> Service ──> DAL ──> data files
```

| Project | Responsibility |
| --- | --- |
| `ToysWarehouse.Domain` | Toys, builders and search predicates. Used by the DAL, service and controller. |
| `ToysWarehouse.Dal` | Reads CSV and JSON files and turns records into toys |
| `ToysWarehouse.Service` | Search, sorting, statistics, business validation |
| `ToysWarehouse.Controller` | Parses command lines, runs commands, prepares responses |
| `ToysWarehouse.View` | Reads input and displays responses |
| `ToysWarehouse.Main` | Reads the settings and connects the layers |

Transitive project references are disabled in `Directory.Build.props`, so a layer cannot use
another layer that it does not reference. For example, the view cannot call the service or the DAL.

## Settings and data

Both are in `src/ToysWarehouse.Main/Resources`. `app.properties` sets the developer information,
the view (`Console` or `Plain`), caching, logging and the data file for each category.

A data file can be `.csv` (semicolon-separated, with a header line) or `.json` (an array of objects).
The extension selects the format.

## Adding a category

1. Add a value to `ToyCategory` and a class derived from `Toy` with its builder.
2. Add a mapper derived from `ToyMapper`.
3. Register the mapper in `ToyDaoFactory` and the data file in `app.properties`.

No changes are needed in the service, controller or view logic; only the category list in the `find` help text.
