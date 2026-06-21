using FraudGuard.Transaction.Application.Dtos;
using FraudGuard.Transaction.Application.Services.Abstract;
using FraudGuard.Transaction.Domain;
using FraudGuard.Transaction.Domain.Enums;
using FraudGuard.Transaction.Domain.Handlers;
using FraudGuard.Transaction.Domain.Repositories;

namespace FraudGuard.Transaction.Application.Services.Concrete;

public class TransactionQueryService(ITransactionRepository transactionRepository) : ServiceHandler, ITransactionQueryService
{
    public async Task<BaseResponse> GetTransactionByIdAsync(Guid id)
    {
        return await ExecuteAsync(async () =>
        {
            var query = "SELECT * FROM transactions WHERE id = @Id LIMIT 1;";

            object parameters = new {Id = id};

            var entity = await transactionRepository.GetTransactionAsync(query, parameters);

            if (entity is not null)
            {
                return new TransactionDto
                {
                    Id = entity.Id,
                    SenderAccountId = entity.SenderAccountId,
                    ReceiverAccountId = entity.ReceiverAccountId,
                    Amount = entity.Amount,
                    Currency = entity.Currency,
                    ClientIpAddress = entity.ClientIpAddress,
                    Status = entity.Status
                };
            }

            throw new Exception($"No transaction was found.");
        });
    }

    public async Task<BaseResponse> GetTransactionsAsync()
    {
        return await ExecuteAsync(async () =>
        {
            var query = "SELECT * FROM transactions ORDER BY created_at DESC;";

            var entities = await transactionRepository.GetTransactionsAsync(query);

            if (entities is not null)
            {
                return entities.Select(i => new TransactionDto
                {
                    Id = i.Id,
                    SenderAccountId = i.SenderAccountId,
                    ReceiverAccountId = i.ReceiverAccountId,
                    Amount = i.Amount,
                    Currency = i.Currency,
                    ClientIpAddress = i.ClientIpAddress,
                    Status = i.Status
                });
            }

            throw new Exception($"No transaction was found.");
        });
    }

    public async Task<BaseResponse> GetTransactionsByReceiverAccountAsync(Guid receiverAccountId)
    {
        return await ExecuteAsync(async () =>
        {
            var query = "SELECT * FROM transactions WHERE receiver_account_id = @ReceiverAccountId LIMIT 1;";

            object parameters = new {ReceiverAccountId = receiverAccountId};

            var entity = await transactionRepository.GetTransactionsAsync(query, parameters);

            if (entity is not null)
            {
                return entity.Select(i => new TransactionDto
                {
                    Id = i.Id,
                    SenderAccountId = i.SenderAccountId,
                    ReceiverAccountId = i.ReceiverAccountId,
                    Amount = i.Amount,
                    Currency = i.Currency,
                    ClientIpAddress = i.ClientIpAddress,
                    Status = i.Status
                }).ToList();
            }

            throw new Exception("No transaction was found.");
        });
    }

    public async Task<BaseResponse> GetTransactionsBySenderAccountAsync(Guid senderAccountId)
    {
        return await ExecuteAsync(async () =>
        {
            var query = "SELECT * FROM transactions WHERE sender_account_id = @SenderAccountId LIMIT 1;";

            object parameters = new {SenderAccountId = senderAccountId};

            var entity = await transactionRepository.GetTransactionsAsync(query, parameters);

            if (entity is not null)
            {
                return entity.Select(i => new TransactionDto
                {
                    Id = i.Id,
                    SenderAccountId = i.SenderAccountId,
                    ReceiverAccountId = i.ReceiverAccountId,
                    Amount = i.Amount,
                    Currency = i.Currency,
                    ClientIpAddress = i.ClientIpAddress,
                    Status = i.Status
                }).ToList();
            }

            throw new Exception("No transaction was found.");
        });
    }

    public async Task<BaseResponse> GetTransactionsByStatusAsync(TransactionStatus status)
    {
        return await ExecuteAsync(async () =>
        {
            var query = "SELECT * FROM transactions WHERE status = @Status::transaction_status;";

            object parameters = new {Status = $"{status}"};

            var entity = await transactionRepository.GetTransactionsAsync(query, parameters);

            if (entity is not null)
            {
                return entity.Select(i => new TransactionDto
                {
                    Id = i.Id,
                    SenderAccountId = i.SenderAccountId,
                    ReceiverAccountId = i.ReceiverAccountId,
                    Amount = i.Amount,
                    Currency = i.Currency,
                    ClientIpAddress = i.ClientIpAddress,
                    Status = i.Status
                }).ToList();
            }

            throw new Exception("No transaction was found.");
        });
    }
}