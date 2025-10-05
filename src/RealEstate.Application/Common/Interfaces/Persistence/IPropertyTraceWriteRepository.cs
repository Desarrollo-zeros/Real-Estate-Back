using RealEstate.Domain.Entities;

namespace RealEstate.Application.Common.Interfaces.Persistence;

public interface IPropertyTraceWriteRepository
{
    Task<PropertyTrace> AddAsync(PropertyTrace trace, CancellationToken cancellationToken = default);
    Task UpdateAsync(PropertyTrace trace, CancellationToken cancellationToken = default);
    Task DeleteAsync(PropertyTrace trace, CancellationToken cancellationToken = default);
}
