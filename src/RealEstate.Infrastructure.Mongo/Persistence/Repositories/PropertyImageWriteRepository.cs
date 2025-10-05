using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Domain.Entities;

namespace RealEstate.Infrastructure.Mongo.Persistence.Repositories;

public class PropertyImageWriteRepository : IPropertyImageWriteRepository
{
    private readonly RealEstateDbContext _context;

    public PropertyImageWriteRepository(RealEstateDbContext context)
    {
        _context = context;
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
