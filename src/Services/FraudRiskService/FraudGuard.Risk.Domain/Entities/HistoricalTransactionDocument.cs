using System.Text.Json.Serialization;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FraudGuard.Risk.Domain.Entities;

public class HistoricalTransactionDocument : IEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("transactionId")]
    [BsonGuidRepresentation(GuidRepresentation.Standard)]
    public Guid TransactionId { get; set; }

    [JsonPropertyName("senderAccountId")]
    [BsonGuidRepresentation(GuidRepresentation.Standard)]
    public Guid SenderAccountId { get; set; }

    [JsonPropertyName("receiverAccountId")]
    [BsonGuidRepresentation(GuidRepresentation.Standard)]
    public Guid ReceiverAccountId { get; set; }
    
    [BsonRepresentation(BsonType.Decimal128)]
    [JsonPropertyName("amount")]
    public decimal Amount { get; set; }

    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    [JsonPropertyName("clientIpAddress")]
    public string? ClientIpAddress { get; set; }

    [JsonPropertyName("madeAt")]
    public DateTime MadeAt { get; set; }

    [JsonPropertyName("processedAd")]
    public DateTime ProcessedAt { get; private set; } = DateTime.Now;
}