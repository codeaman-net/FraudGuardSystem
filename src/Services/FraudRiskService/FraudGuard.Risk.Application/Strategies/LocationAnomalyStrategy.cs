using System.Text.Json;
using FraudGuard.Risk.Application.IntegrationEvents;
using FraudGuard.Risk.Domain.Repositories;

namespace FraudGuard.Risk.Application.Strategies;

public class LocationAnomalyStrategy(IHistoricalTransactionRepository historicalTransactionRepository) : IFraudStrategy
{
    public string RuleName => "Location/IP Anomaly";

    public async Task<int> CalculateRiskScoreAsync(TransactionCreatedEvent transaction)
    {
        var documents = await historicalTransactionRepository.ListAsync(i => i.SenderAccountId == transaction.SenderAccountId && i.MadeAt < transaction.CreatedAt && i.MadeAt >= transaction.CreatedAt.AddHours(-1));

        if (documents is not null && documents.Any())
        {
            var lastTransaction = documents.OrderByDescending(i => i.MadeAt).FirstOrDefault();

            var isDifferentLocation = IsDifferentLocation(lastTransaction!.ClientIpAddress!, transaction.ClientIpAddress!);

            return isDifferentLocation ? 25 : 0;
        }

        return 0;
    }

    private static bool IsDifferentLocation(
        string previousIp,
        string currentIp)
    {
        var previousParts = previousIp.Split('.');
        var currentParts = currentIp.Split('.');

        if (previousParts.Length != 4 ||
            currentParts.Length != 4)
        {
            return false;
        }

        return previousParts[0] != currentParts[0] || previousParts[1] != currentParts[1];
    }
}