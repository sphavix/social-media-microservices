using cqrs.core.Events;

namespace cqrs.core.Domain;

/// <summary>
/// Persists events and retrieves the event history for an aggregate.
/// </summary>
/// <remarks>Implementations provide storage and retrieval operations for event-sourced aggregates.</remarks>
public interface IEventStoreRepository
{
    Task SaveAsync(EventModel @event);
    Task<List<EventModel>> FindByAggregateId(Guid aggregateId);
}
