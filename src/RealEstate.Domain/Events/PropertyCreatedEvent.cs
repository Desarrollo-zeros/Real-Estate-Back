using RealEstate.Domain.Common;

namespace RealEstate.Domain.Events;


public record PropertyCreatedEvent(string Id, string Name, decimal Price) : IDomainEvent
{
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}
