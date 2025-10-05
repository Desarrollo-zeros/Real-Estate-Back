using RealEstate.Application.Common.Interfaces.Persistence;

namespace RealEstate.Infrastructure.Mongo.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly RealEstateDbContext _context;

    public UnitOfWork(RealEstateDbContext context)
    {
        _context = context;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        // MongoDB doesn't support transactions in the same way as SQL databases
        // This is a placeholder for compatibility
        return Task.CompletedTask;
    }

    public Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    public Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}
