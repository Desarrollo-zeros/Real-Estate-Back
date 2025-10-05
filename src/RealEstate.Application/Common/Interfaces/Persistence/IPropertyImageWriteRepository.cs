using RealEstate.Domain.Entities;

namespace RealEstate.Application.Common.Interfaces.Persistence;

public interface IPropertyImageWriteRepository
{
    Task<PropertyImage> AddAsync(PropertyImage image, CancellationToken cancellationToken = default);
    Task UpdateAsync(PropertyImage image, CancellationToken cancellationToken = default);
    Task DeleteAsync(PropertyImage image, CancellationToken cancellationToken = default);
}
