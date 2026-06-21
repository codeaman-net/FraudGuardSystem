using FraudGuard.Transaction.Domain;
using FraudGuard.Transaction.Domain.Enums;

namespace FraudGuard.Transaction.Application.Services.Abstract;

public interface ITransactionQueryService
{
    Task<BaseResponse> GetTransactionByIdAsync(Guid id);
    Task<BaseResponse> GetTransactionsAsync();
    Task<BaseResponse> GetTransactionsByStatusAsync(TransactionStatus status);
    Task<BaseResponse> GetTransactionsBySenderAccountAsync(Guid senderAccountId);
    Task<BaseResponse> GetTransactionsByReceiverAccountAsync(Guid receiverAccountId);
}