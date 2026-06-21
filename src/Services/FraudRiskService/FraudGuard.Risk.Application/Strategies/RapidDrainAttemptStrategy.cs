using FraudGuard.Risk.Application.Abstractions;
using FraudGuard.Risk.Application.IntegrationEvents;
using FraudGuard.Risk.Application.Models;
using FraudGuard.Risk.Application.Services;

namespace FraudGuard.Risk.Application.Strategies;

public class RapidDrainAttemptStrategy(ICacheService cacheService) : IFraudStrategy
{
    public string RuleName => "Rapid Drain Attempt";

    public async Task<int> CalculateRiskScoreAsync(TransactionCreatedEvent transaction)
    {
        var key = CacheKeys.Account(transaction.SenderAccountId.ToString());

        var jsonValue = await cacheService.GetAsync<AccountModel>(key);

        if (jsonValue is not null)
        {
            var ratio = transaction.Amount/jsonValue.Balance;
            return ratio > 0.95m  ? 5 : 0;
        }

        return 0;
    }
}