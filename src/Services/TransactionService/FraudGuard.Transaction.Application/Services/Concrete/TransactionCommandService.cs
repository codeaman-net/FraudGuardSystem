using FraudGuard.Transaction.Application.Dtos;
using FraudGuard.Transaction.Application.Services.Abstract;
using FraudGuard.Transaction.Domain;
using FraudGuard.Transaction.Domain.Handlers;
using FraudGuard.Transaction.Domain.Repositories;

namespace FraudGuard.Transaction.Application.Services.Concrete;

public class TransactionCommandService(ITransactionRepository transactionRepository) : ServiceHandler, ITransactionCommandService
{
    public async Task<BaseResponse> CreateTransaction(CreateTransactionDto dto)
    {
        return await ExecuteAsync(async () =>
        {
            return await transactionRepository.CreateTransactionAsync(dto.SenderAccountId, dto.ReceiverAccountId, dto.Amount, dto.Currency!, dto.ClientIpAddress!);
        });
    }

    public async Task<BaseResponse> UpdateTransactionStatus(UpdateTransactionStatusDto dto)
    {
        return await ExecuteAsync(async () =>
        {
            var query = "SELECT * FROM transactions WHERE id = @Id";
            object parameters = new {dto.Id};

            var transaction = await transactionRepository.GetTransactionAsync(query, parameters);

            if (transaction is not null)
            {
                switch (dto.Status)
                {
                    case Domain.Enums.TransactionStatus.Completed:
                        transaction.Completed();
                        break;
                    case Domain.Enums.TransactionStatus.Failed:
                        transaction.Failed();
                        break;
                    default:
                        break;
                }

                return await transactionRepository.UpdateTransactionStatus(transaction.Status, transaction.Id);
            }

            throw new Exception("No transaction was found.");
        });
    }
}