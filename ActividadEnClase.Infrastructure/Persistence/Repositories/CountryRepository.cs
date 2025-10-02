using ActividadEnClase.Application.Abstractions;
using ActividadEnClase.Domain.Entities;
using ActividadEnClase.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ActividadEnClase.Infrastructure.Persistence.Repositories;

public class CountryRepository : ICountryRepository
{
    private readonly AppDbContext _context;

    public CountryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Country>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Countries
            .Include(c => c.Regions)
            .ToListAsync(cancellationToken);
    }

    public async Task<Country?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Countries
            .Include(c => c.Regions)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<Country> AddAsync(Country country, CancellationToken cancellationToken = default)
    {
        _context.Countries.Add(country);
        await _context.SaveChangesAsync(cancellationToken);
        return country;
    }

    public async Task<Country> UpdateAsync(Country country, CancellationToken cancellationToken = default)
    {
        _context.Countries.Update(country);
        await _context.SaveChangesAsync(cancellationToken);
        return country;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var country = await _context.Countries.FindAsync(id);
        if (country != null)
        {
            _context.Countries.Remove(country);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
