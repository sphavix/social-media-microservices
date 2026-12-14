using Confluent.Kafka;
using cqrs.core.Events;
using cqrs.core.Producers;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace Post.Command.Infrastructure.Producers
{
    public class EventProducer : IEventProducer
    {
        private readonly ProducerConfig _config;

        public EventProducer(IOptions<ProducerConfig> config)
        {
            _config = config.Value;
        }
        public async Task ProduceAsync<T>(string topic, T @event) where T : BaseEvent
        {
            // Create a Kafka producer with the provided configuration. using var ensures that the producer is disposed of properly after use.
            using var producer = new ProducerBuilder<string, string>(_config)
                .SetKeySerializer(Serializers.Utf8)
                .SetValueSerializer(Serializers.Utf8)
                .Build();

            var eventMessage = new Message<string, string>
            {
                Key = Guid.NewGuid().ToString(), // Generate a unique key for the message
                Value = JsonSerializer.Serialize(@event, @event.GetType()) // Serialize the event to JSON
            };

            // Produce the message to the specified Kafka topic asynchronously.
            var deliveryResult = await producer.ProduceAsync(topic, eventMessage);

            if(deliveryResult.Status == PersistenceStatus.NotPersisted)
            {
                throw new Exception($"Failed to produce {@event.GetType().Name} to topic {topic}. Status: {deliveryResult.Status}");
            }
        }
    }
}
