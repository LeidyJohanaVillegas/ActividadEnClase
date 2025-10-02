using ActividadEnClase.Application.Abstractions;
using ActividadEnClase.Domain.Entities;
using ActividadEnClase.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ActividadEnClase.Infrastructure.Persistence.Repositories;

public class BranchRepository : IBranchRepository
{
    private readonly AppDbContext _context;

    public BranchRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Branch>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Branches
            .Include(b => b.City)
            .ThenInclude(c => c.Region)
            .ThenInclude(r => r.Country)
            .Include(b => b.Company)
            .ToListAsync(cancellationToken);
    }

    public async Task<Branch?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Branches
            .Include(b => b.City)
            .ThenInclude(c => c.Region)
            .ThenInclude(r => r.Country)
            .Include(b => b.Company)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
    }

    public async Task<Branch> AddAsync(Branch branch, CancellationToken cancellationToken = default)
    {
        _context.Branches.Add(branch);
        await _context.SaveChangesAsync(cancellationToken);
        return branch;
    }

    public async Task<Branch> UpdateAsync(Branch branch, CancellationToken cancellationToken = default)
    {
        _context.Branches.Update(branch);
        await _context.SaveChangesAsync(cancellationToken);
        return branch;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var branch = await _context.Branches.FindAsync(id);
        if (branch != null)
        {
            _context.Branches.Remove(branch);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<IEnumerable<Branch>> GetByCompanyIdAsync(int companyId, CancellationToken cancellationToken = default)
    {
        return await _context.Branches
            .Include(b => b.City)
            .ThenInclude(c => c.Region)
            .ThenInclude(r => r.Country)
            .Where(b => b.CompanyId == companyId)
            .ToListAsync(cancellationToken);
    }
}
