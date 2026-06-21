using FraudGuard.Account.Domain.Enums;
using FraudGuard.Account.Domain.Repositories;
using Microsoft.Extensions.Configuration;

namespace FraudGuard.Account.Infrastructure.Repositories.PostgreSql;

public class AccountRepository(IConfiguration configuration) : Repository<Domain.Entities.Account>(configuration, "PostgreSql"), IAccountRepository
{
    public async Task<Guid> CreateAccountAsync(decimal balance, string currency)
    {
        string command = "INSERT INTO accounts (account_number, balance, currency) VALUES (@AccountNumber, @Balance, @Currency) RETURNING id;";

        Random random = new();
        long nineDigitNumber = random.NextInt64(10000000000000000, 99999999999999999);

        object parameters = new
        {
            Currency = currency.ToUpper(),
            AccountNumber = $"{currency.ToUpper()}{nineDigitNumber}",
            Balance = balance
        };

        return await ExecuteScalarAsync<Guid>(command, parameters); 
    }

    public async Task<Domain.Entities.Account?> GetAccountAsync(string query, object parameters)
    {
        return await QueryFirstOrDefaultAsync(query, parameters);
    }

    public async Task<IEnumerable<Domain.Entities.Account>?> GetAccountsAsync(string query, object? parameters = null)
    {
        return await QueryAsync(query, parameters);
    }

    public async Task<int> UpdateStatusAsync(AccountStatus status, Guid id)
    {
        string command = "UPDATE accounts SET status = @Status::account_status, updated_at = NOW() WHERE id = @Id";

        object parameters = new
        {
            Id = id,
            Status = $"{status}"
        };

        return await ExecuteAsync(command, parameters);
    }

    public async Task<int> UpdateBalanceAsync(decimal balance, Guid id)
    {
        string command = "UPDATE accounts SET balance = @Balance, updated_at = NOW() WHERE id = @Id";

        object parameters = new
        {
            Id = id,
            Balance = balance
        };

        return await ExecuteAsync(command, parameters);
    }
}