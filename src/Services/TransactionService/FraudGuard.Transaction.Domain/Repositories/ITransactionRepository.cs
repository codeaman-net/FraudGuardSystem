using FraudGuard.Transaction.Domain.Enums;

namespace FraudGuard.Transaction.Domain.Repositories;

public interface ITransactionRepository
{
    Task<Guid> CreateTransactionAsync(Guid senderAccountId, Guid receiverAccountId, decimal amount, string currency, string clientIpAddress);
    Task<Entities.Transaction?> GetTransactionAsync(string query, object parameters);
    Task<IEnumerable<Entities.Transaction>?> GetTransactionsAsync(string query, object? parameters = null);
    Task<int> UpdateTransactionStatus(TransactionStatus status, Guid id);
}