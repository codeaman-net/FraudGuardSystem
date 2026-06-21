using System.Text.Json.Serialization;
using FraudGuard.Risk.Domain.Enums;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FraudGuard.Risk.Domain.Entities;

[BsonIgnoreExtraElements]
public class FraudAlertDocument : IEntity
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

    [JsonPropertyName("totalRiskScore")]
    public int TotalRiskScore { get; set; }

    [JsonPropertyName("triggeredRules")]
    public List<TriggeredRuleInfo> TriggeredRules { get; set; } = [];

    [JsonPropertyName("status")]
    public FraudAlertStatus Status { get; private set; } = FraudAlertStatus.Investigating;

    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public void Confirmed() => Status = FraudAlertStatus.Confirmed;

    public void Dismissed() => Status = FraudAlertStatus.Dismissed;
}

public class TriggeredRuleInfo
{
    [JsonPropertyName("ruleName")]
    public string? RuleName { get; set; }

    [JsonPropertyName("score")]
    public int Score { get; set; }
}