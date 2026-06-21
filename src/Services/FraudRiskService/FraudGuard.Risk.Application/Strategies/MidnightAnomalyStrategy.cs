using FraudGuard.Risk.Application.IntegrationEvents;
using FraudGuard.Risk.Domain.Repositories;

namespace FraudGuard.Risk.Application.Strategies;

public class MidnightAnomalyStrategy(IHistoricalTransactionRepository historicalTransactionRepository) : IFraudStrategy
{
    public string RuleName => "Midnight Anomaly";

    public async Task<int> CalculateRiskScoreAsync(TransactionCreatedEvent transaction)
    {
        var documents = await historicalTransactionRepository.ListAsync(i => i.SenderAccountId == transaction.SenderAccountId && i.MadeAt.Hour >= 2 && i.MadeAt.Hour <= 5);
        var checkCurrentTransactionHour = transaction.CreatedAt.Hour >= 2 && transaction.CreatedAt.Hour <= 5;

        return documents.Any() && checkCurrentTransactionHour ? 15 : 0;
    }
}