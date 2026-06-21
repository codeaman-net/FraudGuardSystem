using FraudGuard.Risk.Application.IntegrationEvents;

namespace FraudGuard.Risk.Application.Observers;

public class SecurityAlertObserver : IFraudObserver
{
    public async Task OnFraudDetectedAsync(TransactionCreatedEvent transaction, int finalRiskScore)
    {
        if (finalRiskScore > 80)
        {
            Console.WriteLine("Administrators were informed!");
        }
    }
}