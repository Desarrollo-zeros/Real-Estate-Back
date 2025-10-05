using Microsoft.EntityFrameworkCore;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Domain.Entities;

namespace RealEstate.Infrastructure.Mongo.Persistence.Repositories;

public class PropertyImageRepository : IPropertyImageRepository
{
    private readonly RealEstateDbContext _context;

    public PropertyImageRepository(RealEstateDbContext context)
    {
        _context = context;
    }

    public async Task<PropertyImage?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        return await _context.PropertyImages
            .FirstOrDefaultAsync(i => i.Id == id && !i.IsDeleted, cancellationToken);
    }

    public async Task<IReadOnlyList<PropertyImage>> GetByIdListAsync(string Id, CancellationToken cancellationToken = default)
    {
        return await _context.PropertyImages
            .Where(i => i.IdProperty == Id && !i.IsDeleted)
            .ToListAsync(cancellationToken);
    }

    public async Task<PropertyImage> AddAsync(PropertyImage image, CancellationToken cancellationToken = default)
    {
        await _context.PropertyImages.AddAsync(image, cancellationToken);
        return image;
    }

    public Task UpdateAsync(PropertyImage image, CancellationToken cancellationToken = default)
    {
        _context.PropertyImages.Update(image);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(PropertyImage image, CancellationToken cancellationToken = default)
    {
        _context.PropertyImages.Remove(image);
        return Task.CompletedTask;
    }
}
