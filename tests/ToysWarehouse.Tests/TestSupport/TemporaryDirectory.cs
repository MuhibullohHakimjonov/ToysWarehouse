namespace ToysWarehouse.Tests.TestSupport;

/// <summary>A directory that is deleted together with its files after a test.</summary>
internal sealed class TemporaryDirectory : IDisposable
{
    private readonly string _path = Directory.CreateTempSubdirectory("toys-warehouse-").FullName;

    public string GetPath(string fileName) => Path.Combine(_path, fileName);

    public string Write(string fileName, params string[] lines)
    {
        string path = GetPath(fileName);
        File.WriteAllLines(path, lines);
        return path;
    }

    public void Dispose() => Directory.Delete(_path, recursive: true);
}
