using Microsoft.EntityFrameworkCore;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Models;
using RealEstate.Domain.Entities;

namespace RealEstate.Infrastructure.Mongo.Persistence.Repositories;

public class PropertyTraceReadRepository : IPropertyTraceReadRepository
{
    private readonly RealEstateDbContext _context;

    public PropertyTraceReadRepository(RealEstateDbContext context)
    {
        _context = context;
    }

    public async Task<PropertyTrace?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var trace = await _context.PropertyTraces
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted, cancellationToken);

        if (trace != null)
        {
            var property = await _context.Properties
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted, cancellationToken);
            trace.LoadProperty(property);
        }

        return trace;
    }

    public async Task<IReadOnlyList<PropertyTrace>> GetByIdListAsync(string Id, CancellationToken cancellationToken = default)
    {
        var traces = await _context.PropertyTraces
            .AsNoTracking()
            .Where(t => t.IdProperty == Id && !t.IsDeleted)
            .OrderByDescending(t => t.DateSale)
            .ToListAsync(cancellationToken);

        // Load property information for all traces
        if (traces.Any())
        {
            var propertyIds = traces.Select(t => t.IdProperty).Distinct().ToList();
            var properties = await _context.Properties
                .AsNoTracking()
                .Where(p => propertyIds.Contains(p.Id) && !p.IsDeleted)
                .ToListAsync(cancellationToken);

            var propertiesDict = properties.ToDictionary(p => p.Id);

            foreach (var trace in traces)
            {
                if (propertiesDict.TryGetValue(trace.IdProperty, out var property))
                {
                    trace.LoadProperty(property);
                }
            }
        }

        return traces;
    }

    public async Task<PagedResult<PropertyTrace>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = _context.PropertyTraces
            .AsNoTracking()
            .Where(t => !t.IsDeleted);

        var totalCount = await query.CountAsync(cancellationToken);

        var traces = await query
            .OrderByDescending(t => t.DateSale)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        // Load property information for all traces
        if (traces.Any())
        {
            var propertyIds = traces.Select(t => t.IdProperty).Distinct().ToList();
            var properties = await _context.Properties
                .AsNoTracking()
                .Where(p => propertyIds.Contains(p.Id) && !p.IsDeleted)
                .ToListAsync(cancellationToken);

            var propertiesDict = properties.ToDictionary(p => p.Id);

            foreach (var trace in traces)
            {
                if (propertiesDict.TryGetValue(trace.IdProperty, out var property))
                {
                    trace.LoadProperty(property);
                }
            }
        }

        return new PagedResult<PropertyTrace>(traces, page, pageSize, totalCount);
    }
}
