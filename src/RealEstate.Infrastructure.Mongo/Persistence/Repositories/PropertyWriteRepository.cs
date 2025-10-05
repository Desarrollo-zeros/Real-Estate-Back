using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Domain.Entities;

namespace RealEstate.Infrastructure.Mongo.Persistence.Repositories;

public class PropertyWriteRepository : IPropertyWriteRepository
{
    private readonly RealEstateDbContext _context;

    public PropertyWriteRepository(RealEstateDbContext context)
    {
        _context = context;
    }

    public async Task<Property> AddAsync(Property property, CancellationToken cancellationToken = default)
    {
        await _context.Properties.AddAsync(property, cancellationToken);
        return property;
    }

    public Task UpdateAsync(Property property, CancellationToken cancellationToken = default)
    {
        _context.Properties.Update(property);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Property property, CancellationToken cancellationToken = default)
    {
        property.MarkAsDeleted();
        _context.Properties.Update(property);
        return Task.CompletedTask;
    }
}
