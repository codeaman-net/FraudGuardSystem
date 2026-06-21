using System.Text.Json.Serialization;

namespace FraudGuard.Risk.Application.Dtos;

public record class HistoricalTransactionDto
{
    [JsonPropertyName("transactionId")]
    public Guid TransactionId { get; set; }

    [JsonPropertyName("senderAccountId")]
    public Guid SenderAccountId { get; set; }

    [JsonPropertyName("receiverAccountId")]
    public Guid ReceiverAccountId { get; set; }

    [JsonPropertyName("amount")]
    public decimal Amount { get; set; }
    
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    [JsonPropertyName("clientIpaddress")]
    public string? ClientIpAddress { get; set; }

    [JsonPropertyName("processcedAt")]
    public DateTime ProcessedAt { get; set; }
}