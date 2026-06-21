using FraudGuard.Risk.Application.IntegrationEvents;
using FraudGuard.Risk.Domain.Repositories;

namespace FraudGuard.Risk.Application.Strategies;

public class NewBeneficiaryRiskStrategy(IHistoricalTransactionRepository historicalTransactionRepository) : IFraudStrategy
{
    public string RuleName => "New Beneficiary Risk";

    public async Task<int> CalculateRiskScoreAsync(TransactionCreatedEvent transaction)
    {
        var documents = await historicalTransactionRepository.ListAsync(i => i.SenderAccountId == transaction.SenderAccountId && i.ReceiverAccountId == transaction.ReceiverAccountId);

        if (documents is not null && documents.Any())
        {
            var countTransactions = documents.Count();

            return countTransactions < 1 ? 10 : 0;
        }

        return 0;
    }
}