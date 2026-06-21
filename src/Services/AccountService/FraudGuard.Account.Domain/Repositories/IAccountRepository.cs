using FraudGuard.Account.Domain.Enums;

namespace FraudGuard.Account.Domain.Repositories;

public interface IAccountRepository
{
    Task<Guid> CreateAccountAsync(decimal balance, string currency);
    Task<Entities.Account?> GetAccountAsync(string query, object parameters);
    Task<IEnumerable<Entities.Account>?> GetAccountsAsync(string query, object? parameters = null);
    Task<int> UpdateStatusAsync(AccountStatus status, Guid id);
    Task<int> UpdateBalanceAsync(decimal balance, Guid id);
}