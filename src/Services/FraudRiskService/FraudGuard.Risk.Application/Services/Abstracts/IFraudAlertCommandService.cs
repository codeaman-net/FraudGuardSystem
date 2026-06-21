using FraudGuard.Risk.Application.Dtos;
using FraudGuard.Risk.Domain;

namespace FraudGuard.Risk.Application.Services.Abstracts;

public interface IFraudAlertCommandService
{
    Task CreateFraudAlertDocumentAsync(CreateFraudAlertDto dto);
    Task<BaseResponse> UpdateFraudAlertDocumentAsync(UpdateFraudAlertDto dto);
}