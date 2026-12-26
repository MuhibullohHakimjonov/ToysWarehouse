using ToysWarehouse.Controller;

namespace ToysWarehouse.View;

/// <summary>Shows tables as aligned columns.</summary>
public sealed class ConsoleView : TextView
{
    private const string ColumnGap = "  ";

    public ConsoleView(IController controller, ApplicationInfo info, TextReader input, TextWriter output)
        : base(controller, info, input, output)
    {
    }

    protected override void ShowTable(ResponseTable table)
    {
        int[] widths = table.Columns
            .Select((column, index) => table.Rows.Select(row => row[index].Length).Append(column.Header.Length).Max())
            .ToArray();

        WriteRow(table.Columns.Select(column => column.Header).ToList());
        Output.WriteLine(string.Join(ColumnGap, widths.Select(width => new string('-', width))));
        foreach (IReadOnlyList<string> row in table.Rows)
        {
            WriteRow(row);
        }

        Output.WriteLine();

        void WriteRow(IReadOnlyList<string> cells)
        {
            IEnumerable<string> aligned = cells.Select((cell, index) =>
                table.Columns[index].IsNumeric ? cell.PadLeft(widths[index]) : cell.PadRight(widths[index]));
            Output.WriteLine(string.Join(ColumnGap, aligned).TrimEnd());
        }
    }
}
