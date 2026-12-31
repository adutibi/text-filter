using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using TextFilter.Contracts;

namespace TextFilter.Messaging;

public sealed class RabbitBus : IDisposable
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly object _gate = new();

    public RabbitBus(string uri)
    {
        var factory = new ConnectionFactory
        {
            Uri = new Uri(uri),
            DispatchConsumersAsync = true,
            AutomaticRecoveryEnabled = true
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();
        DeclareTopology();
    }

    public void Publish<T>(string exchange, string routingKey, T message)
    {
        var body = JsonMessage.Serialize(message);
        lock (_gate)
        {
            var properties = _channel.CreateBasicProperties();
            properties.Persistent = true;
            _channel.BasicPublish(exchange, routingKey, properties, body);
        }
    }

    public uint QueueDepth(string queue)
    {
        lock (_gate)
        {
            return _channel.MessageCount(queue);
        }
    }

    public void Consume<T>(string queue, Func<T, Task> handler)
    {
        _channel.BasicQos(0, 1, false);
        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.Received += (_, args) => HandleDelivery(args, handler);
        _channel.BasicConsume(queue, autoAck: false, consumer);
    }

    public void Dispose()
    {
        _channel.Dispose();
        _connection.Dispose();
    }

    private void DeclareTopology()
    {
        DeclareExchange(RabbitTopology.WorkExchange, ExchangeType.Direct);
        DeclareExchange(RabbitTopology.ResultExchange, ExchangeType.Direct);
        DeclareExchange(RabbitTopology.EventExchange, ExchangeType.Fanout);

        BindQueue(RabbitTopology.ChunkQueue, RabbitTopology.WorkExchange, RabbitTopology.ChunkRoutingKey);
        BindQueue(RabbitTopology.ResultQueue, RabbitTopology.ResultExchange, RabbitTopology.ResultRoutingKey);
        BindFanout(RabbitTopology.LoggingQueue, RabbitTopology.EventExchange);
    }

    private void DeclareExchange(string name, string type) =>
        _channel.ExchangeDeclare(name, type, durable: true, autoDelete: false);

    private void BindQueue(string queue, string exchange, string routingKey)
    {
        _channel.QueueDeclare(queue, durable: true, exclusive: false, autoDelete: false);
        _channel.QueueBind(queue, exchange, routingKey);
    }

    private void BindFanout(string queue, string exchange)
    {
        _channel.QueueDeclare(queue, durable: true, exclusive: false, autoDelete: false);
        _channel.QueueBind(queue, exchange, routingKey: string.Empty);
    }

    private async Task HandleDelivery<T>(BasicDeliverEventArgs args, Func<T, Task> handler)
    {
        try
        {
            var message = JsonMessage.Deserialize<T>(args.Body.Span);
            await handler(message).ConfigureAwait(false);
            Ack(args.DeliveryTag);
        }
        catch
        {
            Nack(args.DeliveryTag);
        }
    }

    private void Ack(ulong tag)
    {
        lock (_gate)
        {
            _channel.BasicAck(tag, multiple: false);
        }
    }

    private void Nack(ulong tag)
    {
        lock (_gate)
        {
            _channel.BasicNack(tag, multiple: false, requeue: true);
        }
    }
}
