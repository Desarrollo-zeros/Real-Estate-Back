namespace RealEstate.Domain.Common;

public interface IDomainEvent
{
    DateTime OccurredOn { get; }
}
