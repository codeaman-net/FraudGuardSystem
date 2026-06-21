using FraudGuard.Risk.Application.IntegrationEvents;
using FraudGuard.Risk.Domain.Repositories;

namespace FraudGuard.Risk.Application.Strategies;

public class VelocityCheckStrategy(IHistoricalTransactionRepository historicalTransactionRepository) : IFraudStrategy
{
    public string RuleName => "Velocity Check";

    public async Task<int> CalculateRiskScoreAsync(TransactionCreatedEvent transaction)
    {
        var documents = await historicalTransactionRepository.ListAsync(i => i.SenderAccountId == transaction.SenderAccountId && i.MadeAt > DateTime.Now.AddMinutes(-5));

        if (documents is not null && documents.Any())
        {
            var velocity = documents.Count();

            return velocity >= 3 ? 30 : 0;
        }

        return 0;
    }
}