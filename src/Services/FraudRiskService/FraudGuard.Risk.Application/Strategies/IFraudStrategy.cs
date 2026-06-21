using FraudGuard.Risk.Application.IntegrationEvents;

namespace FraudGuard.Risk.Application.Strategies;

public interface IFraudStrategy
{
    string RuleName { get; }
    Task<int> CalculateRiskScoreAsync(TransactionCreatedEvent transaction);
}