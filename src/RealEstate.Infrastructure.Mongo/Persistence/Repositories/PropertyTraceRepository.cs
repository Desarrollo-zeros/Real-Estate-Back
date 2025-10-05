using Microsoft.EntityFrameworkCore;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Domain.Entities;

namespace RealEstate.Infrastructure.Mongo.Persistence.Repositories;

public class PropertyTraceRepository : IPropertyTraceRepository
{
    private readonly RealEstateDbContext _context;

    public PropertyTraceRepository(RealEstateDbContext context)
    {
        _context = context;
    }

    public async Task<PropertyTrace?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var trace = await _context.PropertyTraces
            .FirstOrDefaultAsync(t => t.IdProperty == id && !t.IsDeleted, cancellationToken);

        if (trace != null)
        {
            var property = await _context.Properties
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted, cancellationToken);
            trace.LoadProperty(property);
        }

        return trace;
    }

    public async Task<IReadOnlyList<PropertyTrace>> GetByIdListAsync(string Id, CancellationToken cancellationToken = default)
    {
        var traces = await _context.PropertyTraces
            .Where(t => t.IdProperty == Id && !t.IsDeleted)
            .OrderByDescending(t => t.DateSale)
            .ToListAsync(cancellationToken);

        // Load property information for all traces
        if (traces.Any())
        {
            var propertyIds = traces.Select(t => t.IdProperty).Distinct().ToList();
            var properties = await _context.Properties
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

    public async Task<PropertyTrace> AddAsync(PropertyTrace trace, CancellationToken cancellationToken = default)
    {
        await _context.PropertyTraces.AddAsync(trace, cancellationToken);
        return trace;
    }

    public Task UpdateAsync(PropertyTrace trace, CancellationToken cancellationToken = default)
    {
        _context.PropertyTraces.Update(trace);
        return Task.CompletedTask;
    }
}
