using RealEstate.Domain.Entities;

namespace RealEstate.Application.Common.Interfaces.Persistence;

public interface IPropertyImageReadRepository
{
    Task<PropertyImage?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PropertyImage>> GetByIdListAsync(string Id, CancellationToken cancellationToken = default);
}
