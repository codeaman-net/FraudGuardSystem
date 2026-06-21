using System.Text.Json.Serialization;
using FraudGuard.Transaction.Domain.Enums;

namespace FraudGuard.Transaction.Domain.Entities;

public class Transaction : IEntity
{
    [JsonPropertyName("id")]
    public Guid Id { get; private set; }

    [JsonPropertyName("senderAccountId")]
    public Guid SenderAccountId { get; private set; }

    [JsonPropertyName("receiverAccountId")]
    public Guid ReceiverAccountId { get; private set; }

    [JsonPropertyName("amount")]
    public decimal Amount { get; private set; }

    [JsonPropertyName("currency")]
    public string Currency { get; private set; } = string.Empty;

    [JsonPropertyName("clientIpAddress")]
    public string ClientIpAddress { get; private set; } = string.Empty;

    [JsonPropertyName("status")]
    public TransactionStatus Status { get; private set; }

    public Transaction(){}

    public void Completed() => Status = TransactionStatus.Completed;

    public void Failed() => Status = TransactionStatus.Failed;
}