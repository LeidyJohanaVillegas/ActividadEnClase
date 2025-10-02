using ActividadEnClase.Domain.Entities;

namespace ActividadEnClase.Application.Abstractions;

public interface ICityRepository
{
    Task<IEnumerable<City>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<City?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<City> AddAsync(City city, CancellationToken cancellationToken = default);
    Task<City> UpdateAsync(City city, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<City>> GetByRegionIdAsync(int regionId, CancellationToken cancellationToken = default);
}
