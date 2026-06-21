using System.Text.Json.Serialization;
using FraudGuard.Transaction.Domain.Enums;

namespace FraudGuard.Transaction.Application.Dtos;

public record class TransactionDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("senderAccountId")]
    public Guid SenderAccountId { get; set; }

    [JsonPropertyName("receiverAccountId")]
    public Guid ReceiverAccountId { get; set; }

    [JsonPropertyName("amount")]
    public decimal Amount { get; set; }

    [JsonPropertyName("currency")]
    public string Currency { get; set; } = string.Empty;

    [JsonPropertyName("clientIpAddress")]
    public string? ClientIpAddress { get; set; } = string.Empty;

    [JsonPropertyName("status")]
    public TransactionStatus Status { get; set; }
}