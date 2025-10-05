using Microsoft.EntityFrameworkCore;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Models;
using RealEstate.Domain.Entities;

namespace RealEstate.Infrastructure.Mongo.Persistence.Repositories;

public class OwnerReadRepository : IOwnerReadRepository
{
    private readonly RealEstateDbContext _context;

    public OwnerReadRepository(RealEstateDbContext context)
    {
        _context = context;
    }

    public async Task<Owner?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var owner = await _context.Owners
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == id && !o.IsDeleted, cancellationToken);

        if (owner != null)
        {
            var properties = await _context.Properties
                .AsNoTracking()
                .Where(p => p.IdOwner == id && !p.IsDeleted)
                .ToListAsync(cancellationToken);

            owner.LoadProperties(properties);
        }

        return owner;
    }

    public async Task<PagedResult<Owner>> GetOwnersAsync(
        string? name,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Owners
            .AsNoTracking()
            .Where(o => !o.IsDeleted);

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

        // Load properties for each owner
        if (owners.Any())
        {
            var ownerIds = owners.Select(o => o.Id).ToList();
            var properties = await _context.Properties
                .AsNoTracking()
                .Where(p => ownerIds.Contains(p.IdOwner) && !p.IsDeleted)
                .ToListAsync(cancellationToken);

            var propertiesByOwner = properties.GroupBy(p => p.IdOwner)
                .ToDictionary(g => g.Key, g => g.ToList());

            foreach (var owner in owners)
            {
                if (propertiesByOwner.TryGetValue(owner.Id, out var ownerProperties))
                {
                    owner.LoadProperties(ownerProperties);
                }
            }
        }

        return new PagedResult<Owner>(owners, page, pageSize, totalCount);
    }

    public async Task<IReadOnlyList<Owner>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Owners
            .AsNoTracking()
            .Where(o => !o.IsDeleted)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(string id, CancellationToken cancellationToken = default)
    {
        return await _context.Owners
            .AsNoTracking()
            .AnyAsync(o => o.Id == id && !o.IsDeleted, cancellationToken);
    }
}
