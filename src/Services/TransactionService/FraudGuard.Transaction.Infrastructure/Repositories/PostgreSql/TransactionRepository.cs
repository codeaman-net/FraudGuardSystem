using FraudGuard.Transaction.Domain.Enums;
using FraudGuard.Transaction.Domain.Repositories;
using Microsoft.Extensions.Configuration;

namespace FraudGuard.Transaction.Infrastructure.Repositories.PostgreSql;

public class TransactionRepository(IConfiguration configuration) : Repository<Domain.Entities.Transaction>(configuration, "PostgreSql"), ITransactionRepository
{
    public async Task<Guid> CreateTransactionAsync(Guid senderAccountId, Guid receiverAccountId, decimal amount, string currency, string clientIpAddress)
    {
        var command = "INSERT INTO transactions (sender_account_id, receiver_account_id, amount, currency, client_ip_address) VALUES (@SenderAccountId, @ReceiverAccountId, @Amount, @Currency, @ClientIpAddress) RETURNING id;";

        object parameters = new
        {
            SenderAccountId = senderAccountId,
            ReceiverAccountId = receiverAccountId,
            Amount = amount,
            Currency = currency,
            ClientIpAddress = clientIpAddress
        };

        return await ExecuteScalarAsync<Guid>(command, parameters);
    }

    public async Task<Domain.Entities.Transaction?> GetTransactionAsync(string query, object parameters)
    {
        return await QueryFirstOrDefaultAsync(query, parameters);
    }

    public async Task<IEnumerable<Domain.Entities.Transaction>?> GetTransactionsAsync(string query, object? parameters = null)
    {
        return await QueryAsync(query, parameters);
    }

    public async Task<int> UpdateTransactionStatus(TransactionStatus status, Guid id)
    {
        var command = "UPDATE transactions SET status = @Status::transaction_status, updated_at = NOW() WHERE id = @Id";

        object parameters = new
        {
            Id = id,
            Status = $"{status}"
        };

        return await ExecuteAsync(command, parameters);
    }
}