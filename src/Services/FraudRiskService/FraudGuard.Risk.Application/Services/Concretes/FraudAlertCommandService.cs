using FraudGuard.Risk.Application.Dtos;
using FraudGuard.Risk.Application.Services.Abstracts;
using FraudGuard.Risk.Domain;
using FraudGuard.Risk.Domain.Entities;
using FraudGuard.Risk.Domain.Handlers;
using FraudGuard.Risk.Domain.Repositories;

namespace FraudGuard.Risk.Application.Services.Concretes;

public class FraudAlertCommandService(IFraudAlertRepository fraudAlertRepository) : ServiceHadler, IFraudAlertCommandService
{
    public async Task CreateFraudAlertDocumentAsync(CreateFraudAlertDto dto)
    {
        try
        {
            var fraudAlertDocument = new FraudAlertDocument
            {
                TransactionId = dto.TransactionId,
                SenderAccountId = dto.SenderAccountId,
                TotalRiskScore = dto.TotalRiskScore,
                TriggeredRules = dto.TriggeredRules,
            };

            await fraudAlertRepository.CreateAsync(fraudAlertDocument);
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<BaseResponse> UpdateFraudAlertDocumentAsync(UpdateFraudAlertDto dto)
    {
        return await ExecuteAsync(async () =>
        {
            var fraudAlertDocument = await fraudAlertRepository.GetAsync(i => i.TransactionId == dto.TransactionId);

            switch (dto.Status)
            {
                case Domain.Enums.FraudAlertStatus.Confirmed:
                    fraudAlertDocument.Confirmed();
                    break;
                case Domain.Enums.FraudAlertStatus.Dismissed:
                    fraudAlertDocument.Dismissed();
                    break;
                default:
                    break;
            }

            await fraudAlertRepository.UpdateAsync(fraudAlertDocument, i => i.Id == fraudAlertDocument.Id);

            return "Successuly update alert status.";
        });
    }
}