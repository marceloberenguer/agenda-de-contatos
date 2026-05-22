using System.Text;
using System.Text.Json;
using Agenda.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace Agenda.Infrastructure.Messaging.RabbitMQ;

public class MessagePublisher : IMessagePublisher, IDisposable
{
    private const string ExchangeName = "agenda.events";

    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly ILogger<MessagePublisher> _logger;

    public MessagePublisher(IConnection connection, ILogger<MessagePublisher> logger)
    {
        _connection = connection;
        _channel = _connection.CreateModel();
        _logger = logger;

        _channel.ExchangeDeclare(ExchangeName, ExchangeType.Topic, durable: true);
    }

    public Task PublishAsync<T>(T message, string routingKey, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            var json = JsonSerializer.Serialize(message);
            var body = Encoding.UTF8.GetBytes(json);

            var properties = _channel.CreateBasicProperties();
            properties.Persistent = true;
            properties.ContentType = "application/json";
            properties.Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds());

            _channel.BasicPublish(ExchangeName, routingKey, properties, body);
            _logger.LogInformation("Published message to {RoutingKey}: {Message}", routingKey, json);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error publishing message to {RoutingKey}", routingKey);
        }

        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _channel?.Close();
        _channel?.Dispose();
    }
}
