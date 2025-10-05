using RealEstate.Application.Common.Models;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Common.Interfaces.Persistence;

public interface IPropertyTraceReadRepository
{
    Task<PropertyTrace?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PropertyTrace>> GetByIdListAsync(string Id, CancellationToken cancellationToken = default);
    Task<PagedResult<PropertyTrace>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken = default);
}
