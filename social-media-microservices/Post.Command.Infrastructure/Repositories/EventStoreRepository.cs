using cqrs.core.Domain;
using cqrs.core.Events;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Post.Command.Infrastructure.Configurations;

namespace Post.Command.Infrastructure.Repositories;

/// <summary>
/// Provides event store operations for persisting and retrieving events by aggregate identifier.
/// 
/// </summary>
public class EventStoreRepository : IEventStoreRepository
{
    private readonly IMongoCollection<EventModel> _eventStoreCollection;

    public EventStoreRepository(IOptions<MongoDbConfig> config)
    {
        var mongoClient = new MongoClient(config.Value.ConnectionString);
        var database = mongoClient.GetDatabase(config.Value.DatabaseName);
        _eventStoreCollection = database.GetCollection<EventModel>(config.Value.CollectionName);
    }
    public async Task<List<EventModel>> FindByAggregateId(Guid aggregateId)
    {
        return await _eventStoreCollection.Find(x => x.AggregateIdentifier == aggregateId).ToListAsync().ConfigureAwait(false);
    }

    public async Task SaveAsync(EventModel @event)
    {
        await _eventStoreCollection.InsertOneAsync(@event).ConfigureAwait(false);
    }
}
