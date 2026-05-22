namespace Agenda.Infrastructure.Messaging.RabbitMQ.Events;

public record ContactUpdatedEvent(Guid Id, string Name, string Phone, string? Email, DateTime OccurredAt);
