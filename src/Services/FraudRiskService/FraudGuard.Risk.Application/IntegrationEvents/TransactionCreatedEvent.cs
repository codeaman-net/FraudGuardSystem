namespace FraudGuard.Risk.Application.IntegrationEvents;

public class TransactionCreatedEvent
{
    public Guid TransactionId { get; set; }
    public Guid SenderAccountId { get; set; }
    public Guid ReceiverAccountId { get; set; }
    public decimal Amount { get; set; }
    public string? ClientIpAddress { get; set; }
    public DateTime CreatedAt { get; set; }
}