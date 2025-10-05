using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Domain.Entities;

namespace RealEstate.Infrastructure.Mongo.Persistence.Repositories;

public class OwnerWriteRepository : IOwnerWriteRepository
{
    private readonly RealEstateDbContext _context;

    public OwnerWriteRepository(RealEstateDbContext context)
    {
        _context = context;
    }

    public async Task<Owner> AddAsync(Owner owner, CancellationToken cancellationToken = default)
    {
        await _context.Owners.AddAsync(owner, cancellationToken);
        return owner;
    }

    public Task UpdateAsync(Owner owner, CancellationToken cancellationToken = default)
    {
        _context.Owners.Update(owner);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Owner owner, CancellationToken cancellationToken = default)
    {
        owner.MarkAsDeleted();
        _context.Owners.Update(owner);
        return Task.CompletedTask;
    }
}
