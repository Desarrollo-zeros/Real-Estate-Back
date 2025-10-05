using RealEstate.Application.Common.Models;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Common.Interfaces.Persistence;

public interface IPropertyReadRepository
{
    Task<Property?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<PagedResult<Property>> GetPropertiesAsync(
        string? name,
        string? address,
        decimal? minPrice,
        decimal? maxPrice,
        int page,
        int pageSize,
        string? sortBy,
        bool sortDescending,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Property>> GetByIdListAsync(string Id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByCodeInternalAsync(string codeInternal, CancellationToken cancellationToken = default);
    Task<bool> OwnerHasPropertiesAsync(string Id, CancellationToken cancellationToken = default);
}
