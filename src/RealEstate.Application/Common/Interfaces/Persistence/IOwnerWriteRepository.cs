using RealEstate.Domain.Entities;

namespace RealEstate.Application.Common.Interfaces.Persistence;

public interface IOwnerWriteRepository
{
    Task<Owner> AddAsync(Owner owner, CancellationToken cancellationToken = default);
    Task UpdateAsync(Owner owner, CancellationToken cancellationToken = default);
    Task DeleteAsync(Owner owner, CancellationToken cancellationToken = default);
}
