using RealEstate.Domain.Entities;

namespace RealEstate.Application.Common.Interfaces.Persistence;

public interface IPropertyTraceRepository
{
    Task<PropertyTrace?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PropertyTrace>> GetByIdListAsync(string Id, CancellationToken cancellationToken = default);
    Task<PropertyTrace> AddAsync(PropertyTrace trace, CancellationToken cancellationToken = default);
    Task UpdateAsync(PropertyTrace trace, CancellationToken cancellationToken = default);
}
