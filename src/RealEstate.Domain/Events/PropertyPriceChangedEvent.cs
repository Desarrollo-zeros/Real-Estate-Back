using RealEstate.Domain.Common;

namespace RealEstate.Domain.Events;

public record PropertyPriceChangedEvent(string Id, decimal OldPrice, decimal NewPrice) : IDomainEvent
{
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}
