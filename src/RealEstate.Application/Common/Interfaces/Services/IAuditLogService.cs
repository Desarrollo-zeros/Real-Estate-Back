namespace RealEstate.Application.Common.Interfaces.Services;

public interface IAuditLogService
{
    Task LogAsync(string action, string entityType, string entityId, string? userId, object? changes = null, CancellationToken cancellationToken = default);
}
