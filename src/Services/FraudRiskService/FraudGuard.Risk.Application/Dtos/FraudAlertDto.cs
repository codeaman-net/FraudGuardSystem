using System.Text.Json.Serialization;
using FraudGuard.Risk.Domain.Entities;
using FraudGuard.Risk.Domain.Enums;

namespace FraudGuard.Risk.Application.Dtos;

public record class FraudAlertDto
{
    [JsonPropertyName("transactionId")]
    public Guid TransactionId { get; set; }

    [JsonPropertyName("senderAccountId")]
    public Guid SenderAccountId { get; set; }

    [JsonPropertyName("totalRiskScore")]
    public int TotalRiskScore { get; set; }

    [JsonPropertyName("triggeredRules")]
    public List<TriggeredRuleInfo> TriggeredRules { get; set; } = [];

    [JsonPropertyName("status")]
    public FraudAlertStatus Status { get; set; }
}