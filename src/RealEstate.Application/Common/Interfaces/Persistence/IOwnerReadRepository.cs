using RealEstate.Application.Common.Models;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Common.Interfaces.Persistence;

public interface IOwnerReadRepository
{
    Task<Owner?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<PagedResult<Owner>> GetOwnersAsync(string? name, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Owner>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(string id, CancellationToken cancellationToken = default);
}
