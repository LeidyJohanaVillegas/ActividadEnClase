using ActividadEnClase.Application.Abstractions;
using ActividadEnClase.Domain.Entities;
using ActividadEnClase.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ActividadEnClase.Infrastructure.Persistence.Repositories;

public class CompanyRepository : ICompanyRepository
{
    private readonly AppDbContext _context;

    public CompanyRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Company>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Companies
            .Include(c => c.City)
            .ThenInclude(c => c.Region)
            .ThenInclude(r => r.Country)
            .ToListAsync(cancellationToken);
    }

    public async Task<Company?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Companies
            .Include(c => c.City)
            .ThenInclude(c => c.Region)
            .ThenInclude(r => r.Country)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<Company> AddAsync(Company company, CancellationToken cancellationToken = default)
    {
        _context.Companies.Add(company);
        await _context.SaveChangesAsync(cancellationToken);
        return company;
    }

    public async Task<Company> UpdateAsync(Company company, CancellationToken cancellationToken = default)
    {
        _context.Companies.Update(company);
        await _context.SaveChangesAsync(cancellationToken);
        return company;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var company = await _context.Companies.FindAsync(id);
        if (company != null)
        {
            _context.Companies.Remove(company);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
