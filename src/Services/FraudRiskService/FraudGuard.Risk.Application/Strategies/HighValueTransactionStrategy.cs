using FraudGuard.Risk.Application.IntegrationEvents;
using FraudGuard.Risk.Domain.Repositories;

namespace FraudGuard.Risk.Application.Strategies;

public class HighValueTransactionStrategy(IHistoricalTransactionRepository historicalTransactionRepository) : IFraudStrategy
{
    public string RuleName => "High Value Transaction";

    public async Task<int> CalculateRiskScoreAsync(TransactionCreatedEvent transaction)
    {
        var documents = await historicalTransactionRepository.ListAsync(i => i.SenderAccountId == transaction.SenderAccountId);

        if (documents is not null && documents.Any())
        {
            var averageAmount = documents.Average(i => i.Amount);

            var ratio = averageAmount/transaction.Amount;

            return ratio > 5m ? 15 : 0;
        }

        return 0;
    }
}