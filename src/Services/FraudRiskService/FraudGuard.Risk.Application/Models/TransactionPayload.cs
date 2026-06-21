using System.Text.Json.Serialization;
using FraudGuard.Risk.Domain.Converters;
using FraudGuard.Risk.Domain.Enums;

namespace FraudGuard.Risk.Application.Models;

public class TransactionPayload : IPayload
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    
    [JsonPropertyName("sender_account_id")]
    public Guid SenderAccountId { get; set; }

    [JsonPropertyName("receiver_account_id")]
    public Guid ReceiverAccountId { get; set; }

    [JsonPropertyName("amount")]
    public decimal Amount { get; set; }

    [JsonPropertyName("currency")]
    public string Currency { get; set; } = string.Empty;

    [JsonPropertyName("client_ip_address")]
    public string ClientIpAddress { get; set; } = string.Empty;

    [JsonConverter(typeof(TransactionStatusTypeConverter))]
    [JsonPropertyName("status")]
    public TransactionStatus Status { get; set; }

    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; set; }

    [JsonPropertyName("updated_at")]
    public DateTime? UpdateAt { get; set; }
}