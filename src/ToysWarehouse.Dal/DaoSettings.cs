using ToysWarehouse.Domain.Entities;

namespace ToysWarehouse.Dal;

/// <param name="SourceFiles">Path of the data file for each category. The extension selects the format.</param>
/// <param name="UseCache">Whether loaded files are kept in memory until a refresh.</param>
public sealed record DaoSettings(IReadOnlyDictionary<ToyCategory, string> SourceFiles, bool UseCache);
