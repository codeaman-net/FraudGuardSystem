using FraudGuard.Risk.Domain.Entities;

namespace FraudGuard.Risk.Application.Dtos;

public record class CreateFraudAlertDto
{
    public Guid TransactionId { get; set; }
    public Guid SenderAccountId { get; set; }
    public int TotalRiskScore { get; set; }
    public List<TriggeredRuleInfo> TriggeredRules { get; set; } = [];
}