namespace Agenda.Infrastructure.Messaging.RabbitMQ.Events;

public record ContactCreatedEvent(Guid Id, string Name, string Phone, string? Email, DateTime OccurredAt);
