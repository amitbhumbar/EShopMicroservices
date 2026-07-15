
namespace Ordering.Domain.Abstractions;

public abstract class Aggregate<TId> : Entity<TId>, IAggregate<TId>
{
    private readonly List<IDomainEvent> _domainEvent = new();
    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvent.AsReadOnly();

    public void AddDomainEvents(IDomainEvent domainEvent)
    { 
        _domainEvent.Add(domainEvent);
    }

    public IDomainEvent[] ClearDomainEvents()
    {
        IDomainEvent[] dequedEvents = _domainEvent.ToArray();

        _domainEvent.Clear();

        return dequedEvents;
    }
}
