using RealEstate.Application.Common.Models;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Common.Interfaces.Persistence;

public interface IOwnerRepository
{
    // Read operations
    Task<Owner?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<PagedResult<Owner>> GetOwnersAsync(string? name, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Owner>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(string id, CancellationToken cancellationToken = default);
    
    // Write operations
    Task<Owner> AddAsync(Owner owner, CancellationToken cancellationToken = default);
    Task UpdateAsync(Owner owner, CancellationToken cancellationToken = default);
    Task DeleteAsync(Owner owner, CancellationToken cancellationToken = default);
}
