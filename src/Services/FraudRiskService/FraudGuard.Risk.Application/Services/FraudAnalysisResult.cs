using FraudGuard.Risk.Domain.Entities;

namespace FraudGuard.Risk.Application.Services;

public class FraudAnalysisResult
{
    public IEnumerable<TriggeredRuleInfo>? Strategies { get; set; }
}