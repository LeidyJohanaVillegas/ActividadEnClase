using ActividadEnClase.Domain.Entities;

namespace ActividadEnClase.Application.Abstractions;

public interface IBranchRepository
{
    Task<IEnumerable<Branch>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Branch?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Branch> AddAsync(Branch branch, CancellationToken cancellationToken = default);
    Task<Branch> UpdateAsync(Branch branch, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Branch>> GetByCompanyIdAsync(int companyId, CancellationToken cancellationToken = default);
}
