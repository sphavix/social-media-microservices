using cqrs.core.Domain;
using cqrs.core.Handlers;
using cqrs.core.Infrastructure;
using Post.Command.Domain.Aggregates;

namespace Post.Command.Infrastructure.Handlers;

/// <summary>
/// Loads and saves event-sourced post aggregates using an event store.
/// </summary>
/// <remarks>Reconstructs aggregate state by replaying stored events and commits aggregate changes after
/// successful persistence.</remarks>
public class EventSourcingHandler : IEventSourcingHandler<PostAggregate>
{
    private readonly IEventStore _eventStore;

    public EventSourcingHandler(IEventStore eventStore)
    {
        _eventStore = eventStore;
    }

    public async Task<PostAggregate> GetByIdAsync(Guid aggregateId)
    {
        var aggregate = new PostAggregate();

        var events = await _eventStore.GetEventsAsync(aggregateId);

        if(events == null || !events.Any())
        {
            return aggregate;
        }

        aggregate.ReplayEvents(events); // Replay the events to reconstruct the aggregate state

        var latestVersion = events.Select(x => x.Version).Max(); // Get the latest version of the aggregate from the events

        return aggregate;
    }

    public async Task SaveAsync(AggregateRoot aggregate)
    {
        await _eventStore.SaveEventsAsync(aggregate.Id, aggregate.GetUncommittedChanges(), aggregate.Version);
        aggregate.MarkChangesAsCommitted(); // Mark the changes as committed after saving the events
    }
}
