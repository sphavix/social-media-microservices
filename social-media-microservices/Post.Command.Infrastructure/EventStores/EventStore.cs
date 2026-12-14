using cqrs.core.Domain;
using cqrs.core.Events;
using cqrs.core.Exceptions;
using cqrs.core.Infrastructure;
using cqrs.core.Producers;
using Post.Command.Domain.Aggregates;

namespace Post.Command.Infrastructure.EventStores;

/// <summary>
/// Provides access to aggregate event streams.
/// </summary>
/// <remarks>Loads events in version order and saves new events with incremented versions. Throws an <see
/// cref="AggregateNotFoundException"/> when an aggregate has no events and a <see cref="ConcurrencyException"/> when
/// the expected version does not match the stored version.</remarks>
public class EventStore : IEventStore
{
    private readonly IEventStoreRepository _eventStoreRepository;
    private readonly IEventProducer _eventProducer;

    public EventStore(IEventStoreRepository eventStoreRepository, IEventProducer eventProducer)
    {
        _eventStoreRepository = eventStoreRepository;
        _eventProducer = eventProducer;
    }

    public async Task<List<BaseEvent>> GetEventsAsync(Guid aggregateId)
    {
        var eventStream = await _eventStoreRepository.FindByAggregateId(aggregateId).ConfigureAwait(false);

        if(eventStream == null || !eventStream.Any())
        {
            throw new AggregateNotFoundException("Aggregate not found");
        }

        return eventStream.OrderBy(x => x.Version).Select(x => x.EventData).ToList(); // Return the list of BaseEvent objects associated with the aggregate, ordered by version
    }

    public async Task SaveEventsAsync(Guid aggregateId, IEnumerable<BaseEvent> events, int expectedVersion)
    {
        var eventStream = await _eventStoreRepository.FindByAggregateId(aggregateId);

        if(expectedVersion != -1 && eventStream[^1].Version != expectedVersion) // Check if the expected version matches the last event's version in the event stream
        {
            throw new ConcurrencyException();
        }

        var version = expectedVersion;

        foreach (var @event in events) // Iterate through each event in the provided collection of events
        {
            version++;
            @event.Version = version;
            var eventType = @event.GetType().Name;
            var eventModel = new EventModel
            {
                TimeStamp = DateTime.UtcNow,
                AggregateIdentifier = aggregateId,
                AggregateType = nameof(PostAggregate),
                Version = version,
                EventType = eventType,
                EventData = @event
            };
            await _eventStoreRepository.SaveAsync(eventModel);

            var topic = Environment.GetEnvironmentVariable("KAFKA_TOPIC");
            await _eventProducer.ProduceAsync(topic, @event); // Produce the event to the Kafka topic
        }
    }
}
