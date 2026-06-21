using System.Text;
using System.Text.Json;
using FraudGuard.Risk.Application.IntegrationEvents;
using FraudGuard.Risk.Domain.Enums;

namespace FraudGuard.Risk.Application.Observers;

public class AccountBlockerObserver : IFraudObserver
{
    public async Task OnFraudDetectedAsync(TransactionCreatedEvent transaction, int finalRiskScore)
    {
        if (finalRiskScore > 80)
        {
            using var httpClient = new HttpClient();
            using StringContent jsonContent = new(JsonSerializer.Serialize(new { status = AccountStatus.Blocked }),Encoding.UTF8,"application/json");

            await httpClient.PatchAsync($"https://api-gateway.docker.orb.local/gateway/account/status/{transaction.SenderAccountId}", jsonContent);
            await httpClient.PatchAsync($"https://api-gateway.docker.orb.local/gateway/account/status/{transaction.ReceiverAccountId}", jsonContent);
        }
    }
}