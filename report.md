# Progress Report: Toys Warehouse Search System

Subject area: **Toys Warehouse**

## 1. Work plan and progress

The planned dates follow the stage durations in the course guide, counted from September 28, 2026.

| # | Stage | Planned start | Planned end | Actual start | Actual end | Comment |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | Task clarification | 2026-09-28 | 2026-09-28 | TODO | TODO | Subject area, requirements and work plan |
| 2 | Analysis | 2026-09-29 | 2026-09-30 | TODO | TODO | Section 2 |
| 3 | Use cases | 2026-10-01 | 2026-10-02 | TODO | TODO | Section 3 |
| 4 | Search for solutions | 2026-10-03 | 2026-10-09 | TODO | TODO | Layered architecture chosen, section 4 |
| 5 | Software development | 2026-10-10 | 2026-12-04 | TODO | TODO | Domain, DAL, service, controller, view, integration, tests |
| 6 | Development completion | 2026-12-05 | 2026-12-08 | TODO | TODO | Sections 5 and 6 |
| 7 | Presentation | 2026-12-09 | 2026-12-09 | TODO | TODO | Section 7 |

## 2. Analysis

A toy warehouse stores products of different categories. Employees need to find a product quickly,
check its price and stock, and choose toys suitable for a child's age.

Every toy has an ID, name, manufacturer, price, quantity and minimum age. Each category adds its own details:

| Category | Specific details |
| --- | --- |
| Plush | material, height |
| Construction | number of pieces, theme |
| Board game | number of players, duration |
| Vehicle | scale, maximum speed, batteries |
| Robot | number of functions, batteries |

**Basic functionality (MVP)**

- Show the application name, version, creation date, developer and menu at the start
- Read the inventory from text files
- Search by category, name, manufacturer, price and quantity
- Show all products in the selected order
- Show a message when nothing is found and a clear message for every error
- Exit command

**Additional functionality**

- Search by child's age, availability and battery use
- Alternatives (`name=bear|fox`) and exclusions (`exclude=bear`)
- Details of one product and stock statistics
- Help for every command
- Caching, logging and a settings file
- A plain view for screen readers

**Advanced functionality for the future**

- Adding, changing and removing products, with user roles
- Database storage
- Graphical or web interface
- Messages in several languages

## 3. Use cases

| Use case | Action | Result |
| --- | --- | --- |
| Get to know the program | Start it | Name, version, creation date, developer and menu are shown; the program waits for a command |
| Browse the inventory | `list price:desc` | All products, the most expensive first |
| Find by several parameters | `find robots price=20;80 instock=yes` | Robots in stock that cost from 20 to 80 USD |
| Find by one of several names | `find name=bear\|fox` | Products whose name contains "bear" or "fox" |
| Find a gift for a child | `find age=3 battery=no` | Toys suitable for a three-year-old that need no batteries |
| See product details | `show 304` | All details, including players and duration of the game |
| Nothing matches | `find name=unicorn` | "No products were found." |
| Enter a wrong command | `find phones` | An error message with the allowed categories; the program keeps running |
| Update the data | Edit a data file, then `refresh` | The new data is used without a restart |
| Leave the program | `exit` | A farewell message; the program closes |

## 4. Solutions

| Decision | Reason |
| --- | --- |
| Layered architecture, one project per layer | Each layer can be changed and tested separately |
| Immutable entities with builders | A toy with invalid data cannot exist |
| Composable predicates | New search conditions do not require new search methods |
| DAO and factory | The service does not know where data is stored |
| Command pattern with a dictionary | A new command is a new class, not a longer `switch` |
| Interfaces between layers | In-memory data and stubs replace real layers in tests |

## 5. Comparison with the plan

| Functionality | Done | Comment |
| --- | --- | --- |
| Basic | 100% | All ten task requirements are implemented |
| Additional | 100% | |
| Advanced | 0% | Outside the task, which asks only for searching |

All use cases from section 3 work as described.

**"Ideas Worth Implementing" from the course that are implemented**

| Layer | Idea | Where |
| --- | --- | --- |
| Domain | Immutable objects, validation, domain methods | `Toy`, builders, `Guard`, `IsSuitableFor` |
| DAL | Interchangeable formats | `CsvRecordReader`, `JsonRecordReader` |
| DAL | Cache with refresh | `CachingToySource`, `refresh` command |
| Service | DTOs and mapping | `ToyDto` |
| Service | Decorator for logging | `LoggingToyService` |
| Controller | One class per command, dictionary | `CommandProvider` |
| View | Several views, hints, screen-reader output | `ConsoleView`, `PlainView`, `help` |
| Integration | Settings file | `app.properties`, `ConfigurationManager` |

**Limitations**

- The inventory is read-only.
- A malformed line stops the search in its category and in the whole inventory until the file is corrected.
  This is intentional: the error names the file and line, and incomplete results are never shown as complete.
- IDs are checked for duplicates only within one file.

**Recommendations for improvement**: the items under "Advanced functionality for the future" in section 2.

## 6. Testing

The tests use NUnit and are grouped by layer. They cover correct results, boundary values and errors.
Service and controller tests use in-memory data, view tests use a stub controller,
and integration tests run the whole application on its real data files.

Run them with `dotnet test`.

## 7. Demonstration scenario

1. Start the program and show the developer information and menu.
2. `list price:desc`: browsing in the selected order.
3. `find robots price=20;80 instock=yes sort=price`: several parameters at once.
4. `find name=bear|fox`: alternatives, results from several categories.
5. `show 304`: details that exist only for board games.
6. `find name=unicorn`, `find phones`, `price 50 10`: empty result and errors.
7. `stats`: calculations.
8. Change a price in `plush.csv` in the output folder, then `refresh` and `show 101`.
9. Set `view=Plain` in `app.properties`: another view without code changes.
10. `exit`, then `dotnet test`.

**How is low coupling between layers achieved?**
Layers communicate through interfaces: `IController`, `IToyService`, `IToyDao`. Only `Startup` chooses the
implementations. Each layer is a separate project that references only what it needs, and transitive references
are disabled, so the view cannot even see the service or the DAL.

**What are the benefits of this architecture?**
A layer can be replaced without changing the others: robots are stored in JSON and other toys in CSV, and
the service does not know it. Each layer is tested separately with in-memory data.

**Which features of the code are important?**
Predicates that combine with `And`, `Or` and `Not`; immutable toys that are always valid; decorators that add
caching and logging without touching the main code; errors translated from layer to layer
(`DaoException` to `ServiceException` to a failure response).
