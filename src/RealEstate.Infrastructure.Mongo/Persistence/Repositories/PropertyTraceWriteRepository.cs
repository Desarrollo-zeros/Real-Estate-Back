using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Domain.Entities;

namespace RealEstate.Infrastructure.Mongo.Persistence.Repositories;

public class PropertyTraceWriteRepository : IPropertyTraceWriteRepository
{
    private readonly RealEstateDbContext _context;

    public PropertyTraceWriteRepository(RealEstateDbContext context)
    {
        _context = context;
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

    public Task DeleteAsync(PropertyTrace trace, CancellationToken cancellationToken = default)
    {
        trace.MarkAsDeleted();
        _context.PropertyTraces.Update(trace);
        return Task.CompletedTask;
    }
}
