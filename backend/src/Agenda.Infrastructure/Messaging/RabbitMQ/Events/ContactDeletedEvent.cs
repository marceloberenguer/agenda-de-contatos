namespace Agenda.Infrastructure.Messaging.RabbitMQ.Events;

public record ContactDeletedEvent(Guid Id, DateTime OccurredAt);
