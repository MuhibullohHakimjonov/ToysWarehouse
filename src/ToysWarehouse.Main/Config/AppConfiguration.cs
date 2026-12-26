using ToysWarehouse.Dal;
using ToysWarehouse.View;

namespace ToysWarehouse.Main.Config;

/// <param name="LogFile">Path of the log file, or <c>null</c> when logging is off.</param>
public sealed record AppConfiguration(
    ApplicationInfo Info,
    ViewType View,
    DaoSettings Dao,
    string? LogFile);
