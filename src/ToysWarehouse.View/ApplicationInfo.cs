namespace ToysWarehouse.View;

/// <summary>Information shown when the application starts.</summary>
public sealed record ApplicationInfo(
    string Name,
    string Version,
    string CreationDate,
    string DeveloperName,
    string DeveloperEmail);
