using FraudGuard.Risk.Application.Models;
using Rebus.Messages;
using Rebus.Transport;

namespace FraudGuard.Risk.Application.Decorators;

public class HeaderInjectorTransportDecorator(ITransport innerTransport) : ITransport
{
    private readonly ITransport _innerTransport = innerTransport;

    public string Address => _innerTransport.Address;

    public void CreateQueue(string address)
    {
        _innerTransport.CreateQueue(address);
    }

    public async Task<TransportMessage> Receive(ITransactionContext context, CancellationToken cancellationToken)
    {
        var transportMessage = await _innerTransport.Receive(context, cancellationToken);
        
        if (transportMessage == null) return null!;

        var headers = new Dictionary<string, string>(transportMessage.Headers);

        if (!headers.ContainsKey(Headers.ContentType))
        {
            headers[Headers.ContentType] = "application/json;charset=utf-8";
        }

        if (!headers.ContainsKey(Headers.Type))
        {
            var targetType = typeof(DebeziumPayload<TransactionPayload>);
            headers[Headers.Type] = $"{targetType.FullName}, {targetType.Assembly.GetName().Name}";
        }

        return new TransportMessage(headers, transportMessage.Body);
    }

    public Task Send(string destinationAddress, TransportMessage message, ITransactionContext context)
    {
        return _innerTransport.Send(destinationAddress, message, context);
    }
}