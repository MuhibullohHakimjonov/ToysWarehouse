namespace ToysWarehouse.Controller;

/// <summary>Tabular data ready for display. All cells are already converted to text.</summary>
public sealed record ResponseTable(IReadOnlyList<TableColumn> Columns, IReadOnlyList<IReadOnlyList<string>> Rows);

public sealed record TableColumn(string Header, bool IsNumeric = false);
