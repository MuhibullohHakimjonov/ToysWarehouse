using ToysWarehouse.Controller;

namespace ToysWarehouse.View;

/// <summary>Reads well in a screen reader: each value follows its column name, with no table layout.</summary>
public sealed class PlainView : TextView
{
    public PlainView(IController controller, ApplicationInfo info, TextReader input, TextWriter output)
        : base(controller, info, input, output)
    {
    }

    protected override void ShowTable(ResponseTable table)
    {
        foreach (IReadOnlyList<string> row in table.Rows)
        {
            Output.WriteLine(string.Join("; ", row.Select((cell, index) => $"{table.Columns[index].Header}: {cell}")));
        }

        Output.WriteLine();
    }
}
