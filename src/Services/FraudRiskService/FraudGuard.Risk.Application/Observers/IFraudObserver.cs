using FraudGuard.Risk.Application.IntegrationEvents;

namespace FraudGuard.Risk.Application.Observers;

public interface IFraudObserver
{
    Task OnFraudDetectedAsync(TransactionCreatedEvent transaction, int finalRiskScore);
}