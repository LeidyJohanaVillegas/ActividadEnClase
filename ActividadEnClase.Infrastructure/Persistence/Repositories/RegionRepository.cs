using ActividadEnClase.Application.Abstractions;
using ActividadEnClase.Domain.Entities;
using ActividadEnClase.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ActividadEnClase.Infrastructure.Persistence.Repositories;

public class RegionRepository : IRegionRepository
{
    private readonly AppDbContext _context;

    public RegionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Region>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Regions
            .Include(r => r.Country)
            .Include(r => r.Cities)
            .ToListAsync(cancellationToken);
    }

    public async Task<Region?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Regions
            .Include(r => r.Country)
            .Include(r => r.Cities)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<Region> AddAsync(Region region, CancellationToken cancellationToken = default)
    {
        _context.Regions.Add(region);
        await _context.SaveChangesAsync(cancellationToken);
        return region;
    }

    public async Task<Region> UpdateAsync(Region region, CancellationToken cancellationToken = default)
    {
        _context.Regions.Update(region);
        await _context.SaveChangesAsync(cancellationToken);
        return region;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var region = await _context.Regions.FindAsync(id);
        if (region != null)
        {
            _context.Regions.Remove(region);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<IEnumerable<Region>> GetByCountryIdAsync(int countryId, CancellationToken cancellationToken = default)
    {
        return await _context.Regions
            .Include(r => r.Country)
            .Where(r => r.CountryId == countryId)
            .ToListAsync(cancellationToken);
    }
}
