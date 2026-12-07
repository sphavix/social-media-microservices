using cqrs.core.Events;

namespace cqrs.core.Infrastructure;

/// <summary>
/// Persists and retrieves events for an aggregate.
/// </summary>
/// <remarks>Maintains the aggregate's event history and supports optimistic concurrency using an expected
/// version.</remarks>
public interface IEventStore
{
    Task SaveEventsAsync(Guid aggregateId, IEnumerable<BaseEvent> events, int expectedVersion);
    Task<List<BaseEvent>> GetEventsAsync(Guid aggregateId);
}
