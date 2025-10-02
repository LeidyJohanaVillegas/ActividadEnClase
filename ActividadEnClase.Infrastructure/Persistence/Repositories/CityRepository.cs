using ActividadEnClase.Application.Abstractions;
using ActividadEnClase.Domain.Entities;
using ActividadEnClase.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ActividadEnClase.Infrastructure.Persistence.Repositories;

public class CityRepository : ICityRepository
{
    private readonly AppDbContext _context;

    public CityRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<City>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Cities
            .Include(c => c.Region)
            .ThenInclude(r => r.Country)
            .ToListAsync(cancellationToken);
    }

    public async Task<City?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Cities
            .Include(c => c.Region)
            .ThenInclude(r => r.Country)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<City> AddAsync(City city, CancellationToken cancellationToken = default)
    {
        _context.Cities.Add(city);
        await _context.SaveChangesAsync(cancellationToken);
        return city;
    }

    public async Task<City> UpdateAsync(City city, CancellationToken cancellationToken = default)
    {
        _context.Cities.Update(city);
        await _context.SaveChangesAsync(cancellationToken);
        return city;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var city = await _context.Cities.FindAsync(id);
        if (city != null)
        {
            _context.Cities.Remove(city);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<IEnumerable<City>> GetByRegionIdAsync(int regionId, CancellationToken cancellationToken = default)
    {
        return await _context.Cities
            .Include(c => c.Region)
            .ThenInclude(r => r.Country)
            .Where(c => c.RegionId == regionId)
            .ToListAsync(cancellationToken);
    }
}
