using Microsoft.EntityFrameworkCore;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Models;
using RealEstate.Domain.Entities;

namespace RealEstate.Infrastructure.Mongo.Persistence.Repositories;

public class OwnerRepository : IOwnerRepository
{
    private readonly RealEstateDbContext _context;

    public OwnerRepository(RealEstateDbContext context)
    {
        _context = context;
    }

    // Read operations
    public async Task<Owner?> GetByIdAsync(string id, CancellationToken cancellationToken = default)    
    {
        return await _context.Owners
            .FirstOrDefaultAsync(o => o.Id == id && !o.IsDeleted, cancellationToken);
    }

    public async Task<PagedResult<Owner>> GetOwnersAsync(
        string? name,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Owners.Where(o => !o.IsDeleted);

        if (!string.IsNullOrWhiteSpace(name))
        {
            query = query.Where(o => o.Name.Contains(name));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var owners = await query
            .OrderBy(o => o.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Owner>(owners, page, pageSize, totalCount);
    }

    public async Task<IReadOnlyList<Owner>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Owners
            .Where(o => !o.IsDeleted)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(string id, CancellationToken cancellationToken = default)
    {
        return await _context.Owners
            .AnyAsync(o => o.Id == id && !o.IsDeleted, cancellationToken);
    }

    // Write operations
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
