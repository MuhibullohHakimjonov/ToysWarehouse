using ToysWarehouse.Dal.Mappers;
using ToysWarehouse.Dal.Sources;
using ToysWarehouse.Domain.Entities;

namespace ToysWarehouse.Dal;

/// <summary>Creates DAOs that read the files named in <see cref="DaoSettings"/>.</summary>
public sealed class ToyDaoFactory : IToyDaoFactory
{
    private readonly DaoSettings _settings;
    private readonly Dictionary<ToyCategory, IToyDao> _daos;

    public ToyDaoFactory(DaoSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        _settings = settings;

        IToyDao[] daos =
        [
            CreateDao(ToyCategory.Plush, new PlushToyMapper()),
            CreateDao(ToyCategory.Construction, new ConstructionSetMapper()),
            CreateDao(ToyCategory.BoardGame, new BoardGameMapper()),
            CreateDao(ToyCategory.Vehicle, new ToyVehicleMapper()),
            CreateDao(ToyCategory.Robot, new ToyRobotMapper())
        ];
        _daos = daos.ToDictionary(dao => dao.Category);
    }

    public IToyDao GetDao(ToyCategory category) =>
        _daos.TryGetValue(category, out IToyDao? dao)
            ? dao
            : throw new DaoException($"No data access object is registered for category {category}.");

    public IReadOnlyCollection<IToyDao> GetAllDaos() => _daos.Values;

    private IToyDao CreateDao<T>(ToyCategory category, IToyMapper<T> mapper) where T : Toy
    {
        if (!_settings.SourceFiles.TryGetValue(category, out string? path))
        {
            throw new DaoException($"No data file is configured for category {category}.");
        }

        IToySource<T> source = new FileToySource<T>(path, RecordReaderFactory.Create(path), mapper);
        if (_settings.UseCache)
        {
            source = new CachingToySource<T>(source);
        }

        return new ToyDao<T>(category, source);
    }
}
