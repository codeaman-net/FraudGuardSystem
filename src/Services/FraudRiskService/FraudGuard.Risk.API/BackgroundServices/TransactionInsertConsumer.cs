using System.Text;
using System.Text.Json;
using FraudGuard.Risk.Application.Dtos;
using FraudGuard.Risk.Application.IntegrationEvents;
using FraudGuard.Risk.Application.Models;
using FraudGuard.Risk.Application.Observers;
using FraudGuard.Risk.Application.Services;
using FraudGuard.Risk.Application.Services.Abstracts;
using FraudGuard.Risk.Application.Strategies;
using FraudGuard.Risk.Domain;
using FraudGuard.Risk.Domain.Enums;
using Rebus.Handlers;

namespace FraudGuard.Risk.API.BackgroundServices;

public class TransactionInsertConsumer(IHistoricalTransactionCommandService historicalTransactionCommandService, 
                                IFraudAlertCommandService fraudAlertCommandService, 
                                HighValueTransactionStrategy highValueTransactionStrategy, 
                                LocationAnomalyStrategy locationAnomalyStrategy, 
                                MidnightAnomalyStrategy midnightAnomalyStrategy, 
                                NewBeneficiaryRiskStrategy newBeneficiaryRiskStrategy, 
                                RapidDrainAttemptStrategy rapidDrainAttemptStrategy, 
                                VelocityCheckStrategy velocityCheckStrategy) : IHandleMessages<DebeziumPayload<TransactionPayload>>
{
    private const string GatewayBaseUrl = "https://api-gateway.docker.orb.local/gateway";
    private static readonly HttpClient HttpClient = new();
    public async Task Handle(DebeziumPayload<TransactionPayload> message)
    {
        if (message.After is not null)
        {
            switch (message.Op)
            {
                case DebeziumOperationType.Create:
                    await InsertHistoricalTransaction(message.After);
                    var analysisResult = await HandleFraudDetectionProcess(message.After);

                    var totalScore = analysisResult?.Strategies!.Sum(i => i.Score);

                    if (totalScore < 80)
                        await HandleBankingOperation(message.After);
                    else
                    {
                        await HandleTransactionStatus(message.After.Id, TransactionStatus.Failed);
                        await InsertFraudAlert(message.After, analysisResult!);
                    }

                    break;
                default:
                    break;
            }

        }
    }

    static async Task HandleBankingOperation(TransactionPayload transactionPayload)
    {
        var debitResult = await HandleAccountBalance(transactionPayload.SenderAccountId, "debit", transactionPayload.Amount);

        var transactionStatus = debitResult
            ? await HandleAccountBalance(transactionPayload.ReceiverAccountId, "credit", transactionPayload.Amount)
                ? TransactionStatus.Completed
                : TransactionStatus.Failed
            : TransactionStatus.Failed;

        await HandleTransactionStatus(transactionPayload.Id, transactionStatus);
    }

    async Task InsertFraudAlert(TransactionPayload transactionPayload, FraudAnalysisResult fraudAnalysisResult)
    {
        var createFraudAlertDto = new CreateFraudAlertDto
        {
            TransactionId = transactionPayload.Id,
            SenderAccountId = transactionPayload.SenderAccountId,
            TotalRiskScore = fraudAnalysisResult.Strategies!.Sum(i => i.Score),
            TriggeredRules = [.. fraudAnalysisResult.Strategies!]
        };

        await fraudAlertCommandService.CreateFraudAlertDocumentAsync(createFraudAlertDto);
    }

    async Task InsertHistoricalTransaction(TransactionPayload transactionPayload)
    {
        var createHistoricalTransaction = new CreateHistoricalTransactionDto
        {
            TransactionId = transactionPayload.Id,
            SenderAccountId = transactionPayload.SenderAccountId,
            ReceiverAccountId = transactionPayload.ReceiverAccountId,
            Amount = transactionPayload.Amount,
            Currency = transactionPayload.Currency,
            ClientIpAddress = transactionPayload.ClientIpAddress,
            MadeAt = transactionPayload.CreatedAt
        };

        await historicalTransactionCommandService.CreateHistoricalTransactionDocumentAsync(createHistoricalTransaction);
    }

    async Task<FraudAnalysisResult> HandleFraudDetectionProcess(TransactionPayload transactionPayload)
    {
        var transactionCreatedEvent = new TransactionCreatedEvent
        {
            TransactionId = transactionPayload.Id,
            SenderAccountId = transactionPayload.SenderAccountId,
            ReceiverAccountId = transactionPayload.ReceiverAccountId,
            Amount = transactionPayload.Amount,
            ClientIpAddress = transactionPayload.ClientIpAddress,
            CreatedAt = transactionPayload.CreatedAt
        };

        var observers = new List<IFraudObserver>
                        {
                            new AccountBlockerObserver(),
                            new SecurityAlertObserver()
                        };

        var strategies = new List<IFraudStrategy>
                        {
                            highValueTransactionStrategy,
                            locationAnomalyStrategy,
                            midnightAnomalyStrategy,
                            newBeneficiaryRiskStrategy,
                            rapidDrainAttemptStrategy,
                            velocityCheckStrategy
                        };

        var calculator = new FraudCalculator(strategies);

        var fraudAnalysisService = new FraudAnalysisService(calculator, observers);
        return await fraudAnalysisService.ProcessIncomingTransactionAsync(transactionCreatedEvent);
    }

    static async Task<bool> HandleAccountBalance(Guid accountId, string operation, decimal amount)
    {
        var url = new Uri($"{GatewayBaseUrl}/account/{operation}/{accountId}");
        var body = new { balance = amount };

        var result = await PatchJsonAsync<BaseResponse>(url, body);

        return result.Success;
    }

    static async Task HandleTransactionStatus(Guid transactionId, TransactionStatus status)
    {
        var url = new Uri($"{GatewayBaseUrl}/transaction/status/{transactionId}");
        await PatchJsonAsync<BaseResponse>(url, new { status });
    }

    static async Task<T> PatchJsonAsync<T>(Uri requestUri, object payload)
    {
        using var jsonContent = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
        using var response = await HttpClient.PatchAsync(requestUri, jsonContent);

        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<T>(content)!;
    }
}