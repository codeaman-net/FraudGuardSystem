using FraudGuard.Risk.Domain;
using FraudGuard.Risk.Domain.Enums;

namespace FraudGuard.Risk.Application.Services.Abstracts;

public interface IFraudAlertQueryService
{
    Task<BaseResponse> GetFraudAlertDocumentByTransactionAsync(Guid transactionId);
    Task<BaseResponse> GetFraudAlertDocumentsAsync();
    Task<BaseResponse> GetFraudAlertDocumentsBySenderAccountAsync(Guid senderAccountId);
    Task<BaseResponse> GetFraudAlertDocumentsByStatusAsync(FraudAlertStatus status);
}