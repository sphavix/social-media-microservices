using cqrs.core.Domain;

namespace cqrs.core.Handlers;

/// <summary>
/// Defines operations for saving and retrieving aggregate state using event sourcing.
/// T in this case concrete aggregate implementation, which is PostAggregate in our case. This is the aggregate root type managed by the event sourcing handler.
/// </summary>
/// <typeparam name="T">The aggregate root type managed by the event sourcing handler.</typeparam>
public interface IEventSourcingHandler<T>
{
    Task SaveAsync(AggregateRoot aggregate);
    Task<T> GetByIdAsync(Guid aggregateId);
}
