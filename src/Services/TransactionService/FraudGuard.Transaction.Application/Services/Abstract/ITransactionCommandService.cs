using FraudGuard.Transaction.Application.Dtos;
using FraudGuard.Transaction.Domain;

namespace FraudGuard.Transaction.Application.Services.Abstract;

public interface ITransactionCommandService
{
    Task<BaseResponse> CreateTransaction(CreateTransactionDto dto);
    Task<BaseResponse> UpdateTransactionStatus(UpdateTransactionStatusDto dto);
}