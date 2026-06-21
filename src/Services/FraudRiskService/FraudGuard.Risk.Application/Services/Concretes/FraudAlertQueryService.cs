using FraudGuard.Risk.Application.Dtos;
using FraudGuard.Risk.Application.Services.Abstracts;
using FraudGuard.Risk.Domain;
using FraudGuard.Risk.Domain.Enums;
using FraudGuard.Risk.Domain.Handlers;
using FraudGuard.Risk.Domain.Repositories;

namespace FraudGuard.Risk.Application.Services.Concretes;

public class FraudAlertQueryService(IFraudAlertRepository fraudAlertRepository) : ServiceHadler, IFraudAlertQueryService
{   
    public async Task<BaseResponse> GetFraudAlertDocumentByTransactionAsync(Guid transactionId)
    {
        return await ExecuteAsync(async () => 
        {
            var entity = await fraudAlertRepository.GetAsync(i => i.TransactionId == transactionId);

            if (entity is not null)
            {
                return new FraudAlertDto
                {
                    TransactionId = entity.TransactionId,
                    SenderAccountId = entity.SenderAccountId,
                    Status = entity.Status,
                    TotalRiskScore = entity.TotalRiskScore,
                    TriggeredRules = entity.TriggeredRules
                };
            } 

            throw new Exception($"No fraud alert document with transaction {transactionId}");
        });
    }

    public async Task<BaseResponse> GetFraudAlertDocumentsAsync()
    {
        return await ExecuteAsync(async () =>
        {
            var entities = await fraudAlertRepository.ListAsync(i => true);

            if (entities is not null && entities.Any())
            {
                return entities.Select(i => new FraudAlertDto
                {
                    TransactionId = i.TransactionId,
                    SenderAccountId = i.SenderAccountId,
                    Status = i.Status,
                    TotalRiskScore = i.TotalRiskScore,
                    TriggeredRules = i.TriggeredRules
                });
            }

            return entities!;
        });
    }

    public async Task<BaseResponse> GetFraudAlertDocumentsBySenderAccountAsync(Guid senderAccountId)
    {
        return await ExecuteAsync(async () =>
        {
            var entities = await fraudAlertRepository.ListAsync(i => i.SenderAccountId == senderAccountId);

            if (entities is not null && entities.Any())
            {
                return entities.Select(i => new FraudAlertDto
                {
                    TransactionId = i.TransactionId,
                    SenderAccountId = i.SenderAccountId,
                    Status = i.Status,
                    TotalRiskScore = i.TotalRiskScore,
                    TriggeredRules = i.TriggeredRules
                });
            }

            return entities!;
        });
    }

    public async Task<BaseResponse> GetFraudAlertDocumentsByStatusAsync(FraudAlertStatus status)
    {
        return await ExecuteAsync(async () =>
        {
            var entities = await fraudAlertRepository.ListAsync(i => i.Status == status);

            if (entities is not null && entities.Any())
            {
                return entities.Select(i => new FraudAlertDto
                {
                    TransactionId = i.TransactionId,
                    SenderAccountId = i.SenderAccountId,
                    Status = i.Status,
                    TotalRiskScore = i.TotalRiskScore,
                    TriggeredRules = i.TriggeredRules
                });
            }

            return entities!;
        });
    }
}