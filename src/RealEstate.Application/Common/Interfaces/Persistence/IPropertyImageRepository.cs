using RealEstate.Domain.Entities;

namespace RealEstate.Application.Common.Interfaces.Persistence;

public interface IPropertyImageRepository
{
    Task<PropertyImage?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PropertyImage>> GetByIdListAsync(string Id, CancellationToken cancellationToken = default);
    Task<PropertyImage> AddAsync(PropertyImage image, CancellationToken cancellationToken = default);
    Task UpdateAsync(PropertyImage image, CancellationToken cancellationToken = default);
    Task DeleteAsync(PropertyImage image, CancellationToken cancellationToken = default);
}
