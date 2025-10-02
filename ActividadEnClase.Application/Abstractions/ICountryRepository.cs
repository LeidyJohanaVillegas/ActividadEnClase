using ActividadEnClase.Domain.Entities;

namespace ActividadEnClase.Application.Abstractions;

public interface ICountryRepository
{
    Task<IEnumerable<Country>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Country?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Country> AddAsync(Country country, CancellationToken cancellationToken = default);
    Task<Country> UpdateAsync(Country country, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
