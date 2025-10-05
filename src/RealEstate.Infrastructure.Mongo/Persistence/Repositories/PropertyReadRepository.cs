using Microsoft.EntityFrameworkCore;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Models;
using RealEstate.Domain.Entities;

namespace RealEstate.Infrastructure.Mongo.Persistence.Repositories;

public class PropertyReadRepository : IPropertyReadRepository
{
    private readonly RealEstateDbContext _context;

    public PropertyReadRepository(RealEstateDbContext context)
    {
        _context = context;
    }

    public async Task<Property?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var property = await _context.Properties
            .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted, cancellationToken);

        if (property == null)
            return null;

        // Load related data
        var images = await _context.PropertyImages
            .Where(i => i.IdProperty == id && !i.IsDeleted)
            .ToListAsync(cancellationToken);

        var traces = await _context.PropertyTraces
            .Where(t => t.IdProperty == id && !t.IsDeleted)
            .OrderByDescending(t => t.DateSale)
            .ToListAsync(cancellationToken);

        var owner = await _context.Owners
            .FirstOrDefaultAsync(o => o.Id == property.IdOwner && !o.IsDeleted, cancellationToken);

        // Use reflection to set private fields (for demo; in production consider using a factory or internal setters)
        SetPrivateField(property, "_images", images);
        SetPrivateField(property, "_traces", traces);
        SetPrivateField(property, "_owner", owner);

        return property;
    }

    public async Task<PagedResult<Property>> GetPropertiesAsync(
        string? name,
        string? address,
        decimal? minPrice,
        decimal? maxPrice,
        int page,
        int pageSize,
        string? sortBy,
        bool sortDescending,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Properties.Where(p => !p.IsDeleted);

        // Apply filters
        if (!string.IsNullOrWhiteSpace(name))
            query = query.Where(p => p.Name.Contains(name));

        if (!string.IsNullOrWhiteSpace(address))
            query = query.Where(p => p.Address.Contains(address));

        if (minPrice.HasValue)
            query = query.Where(p => p.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(p => p.Price <= maxPrice.Value);

        // Get total count
        var totalCount = await query.CountAsync(cancellationToken);

        // Apply sorting
        query = sortBy?.ToLower() switch
        {
            "price" => sortDescending ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
            "year" => sortDescending ? query.OrderByDescending(p => p.Year) : query.OrderBy(p => p.Year),
            "address" => sortDescending ? query.OrderByDescending(p => p.Address) : query.OrderBy(p => p.Address),
            _ => sortDescending ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name)
        };

        // Apply pagination
        var properties = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        // Load images for each property
        foreach (var property in properties)
        {
            var images = await _context.PropertyImages
                .Where(i => i.IdProperty == property.Id && !i.IsDeleted)
                .ToListAsync(cancellationToken);
            
            property.SetImagen(images);
            
        }

        return new PagedResult<Property>(properties, page, pageSize, totalCount);
    }

    public async Task<IReadOnlyList<Property>> GetByIdListAsync(string Id, CancellationToken cancellationToken = default)
    {
        return await _context.Properties
            .Where(p => p.IdOwner == Id && !p.IsDeleted)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByCodeInternalAsync(string codeInternal, CancellationToken cancellationToken = default)
    {
        return await _context.Properties
            .AnyAsync(p => p.CodeInternal == codeInternal && !p.IsDeleted, cancellationToken);
    }

    public async Task<bool> OwnerHasPropertiesAsync(string Id, CancellationToken cancellationToken = default)
    {
        return await _context.Properties
            .AnyAsync(p => p.IdOwner == Id && !p.IsDeleted, cancellationToken);
    }

    private static void SetPrivateField(object obj, string fieldName, object? value)
    {
        var field = obj.GetType().GetField(fieldName, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        field?.SetValue(obj, value);
    }
}
