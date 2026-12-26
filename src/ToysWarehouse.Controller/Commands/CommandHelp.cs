namespace ToysWarehouse.Controller.Commands;

/// <summary>Text shown to the user about a command.</summary>
public sealed record CommandHelp(string Usage, string Description, params string[] Notes);
