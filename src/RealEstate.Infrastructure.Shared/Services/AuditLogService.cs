using System.Text.Json;
using Microsoft.Extensions.Logging;
using RealEstate.Application.Common.Interfaces.Services;

namespace RealEstate.Infrastructure.Shared.Services;

public class AuditLogService : IAuditLogService
{
    private readonly ILogger<AuditLogService> _logger;

    public AuditLogService(ILogger<AuditLogService> logger)
    {
        _logger = logger;
    }

    public Task LogAsync(string action, string entityType, string entityId, string? userId, object? changes = null, CancellationToken cancellationToken = default)
    {
        var auditEntry = new
        {
            Timestamp = DateTime.UtcNow,
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            UserId = userId ?? "Anonymous",
            Changes = changes
        };

        var logMessage = JsonSerializer.Serialize(auditEntry);
        _logger.LogInformation("AUDIT: {AuditLog}", logMessage);

        return Task.CompletedTask;
    }
}
