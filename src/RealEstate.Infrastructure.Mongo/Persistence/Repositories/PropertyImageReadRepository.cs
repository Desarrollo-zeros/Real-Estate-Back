using Microsoft.EntityFrameworkCore;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Domain.Entities;

namespace RealEstate.Infrastructure.Mongo.Persistence.Repositories;

public class PropertyImageReadRepository : IPropertyImageReadRepository
{
    private readonly RealEstateDbContext _context;

    public PropertyImageReadRepository(RealEstateDbContext context)
    {
        _context = context;
    }

    public async Task<PropertyImage?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        return await _context.PropertyImages
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == id && !i.IsDeleted, cancellationToken);
    }

    public async Task<IReadOnlyList<PropertyImage>> GetByIdListAsync(string Id, CancellationToken cancellationToken = default)
    {
        return await _context.PropertyImages
            .AsNoTracking()
            .Where(i => i.IdProperty == Id && !i.IsDeleted)
            .ToListAsync(cancellationToken);
    }
}
