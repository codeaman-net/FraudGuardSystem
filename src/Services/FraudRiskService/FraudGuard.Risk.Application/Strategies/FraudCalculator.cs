using FraudGuard.Risk.Application.IntegrationEvents;
using FraudGuard.Risk.Domain.Entities;

namespace FraudGuard.Risk.Application.Strategies;

public class FraudCalculator(IEnumerable<IFraudStrategy> strategies)
{
    private readonly IEnumerable<IFraudStrategy> _strategies = strategies;

    public async Task<IEnumerable<TriggeredRuleInfo>> ExecuteAnalysisAsync(TransactionCreatedEvent transaction)
    {
        IEnumerable<TriggeredRuleInfo> triggeredRules = [];
        
        foreach (var strategy in _strategies)
        {
            var score = await strategy.CalculateRiskScoreAsync(transaction);

            triggeredRules = triggeredRules.Append(new TriggeredRuleInfo{ RuleName = strategy.RuleName, Score = score});
        }

        return triggeredRules;
    }
}