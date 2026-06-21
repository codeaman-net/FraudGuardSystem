using FraudGuard.Risk.Application.IntegrationEvents;
using FraudGuard.Risk.Application.Observers;
using FraudGuard.Risk.Application.Strategies;

namespace FraudGuard.Risk.Application.Services;

public class FraudAnalysisService(FraudCalculator calculator, IEnumerable<IFraudObserver> observers)
{
    private readonly FraudCalculator _calculator = calculator;
    private readonly IEnumerable<IFraudObserver> _observers = observers;

    public async Task<FraudAnalysisResult> ProcessIncomingTransactionAsync(TransactionCreatedEvent transaction)
    {
        var analysisResult = new FraudAnalysisResult
        {
            Strategies = await _calculator.ExecuteAnalysisAsync(transaction)
        };

        var totalScore = analysisResult.Strategies.Sum(i => i.Score);

        foreach (var observer in _observers)
        {
            await observer.OnFraudDetectedAsync(transaction, totalScore);
        }

        return analysisResult;
    }
}