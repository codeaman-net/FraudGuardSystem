using FraudGuard.Account.Application.Dtos;
using FraudGuard.Account.Application.Services.Abstract;
using FraudGuard.Account.Domain;
using FraudGuard.Account.Domain.Enums;
using FraudGuard.Account.Domain.Handlers;
using FraudGuard.Account.Domain.Repositories;

namespace FraudGuard.Account.Application.Services.Concrete;

public class AccountQuerySevice(IAccountRepository accountRepository) : ServiceHandler, IAccountQueryService
{
    public async Task<BaseResponse> GetAccountByIdAsync(Guid id)
    {
        return await ExecuteAsync(async () =>
        {
            var query = "SELECT * FROM accounts WHERE id = @Id";
            object parameters = new
            {
                Id = id
            };

            var entity = await accountRepository.GetAccountAsync(query, parameters);

            if (entity is not null)
            {
                return new AccountDto
                {
                    Id = entity.Id,
                    AccountNumber = entity.AccountNumber!,
                    Balance = entity.Balance,
                    Currency = entity.Currency!,
                    Status = entity.Status
                };
            }

            return entity!;
        });
    }

    public async Task<BaseResponse> GetAccountsAsync()
    {
        return await ExecuteAsync(async () =>
        {
            var query = "SELECT * FROM accounts ORDER BY created_at DESC";

            var entities = await accountRepository.GetAccountsAsync(query);

            if (entities is not null)
            {
                return entities.Select(i => new AccountDto
                {
                    Id = i.Id,
                    AccountNumber = i.AccountNumber,
                    Balance = i.Balance,
                    Currency = i.Currency,
                    Status = i.Status
                });
            }

            return entities!;
        });
    }

    public async Task<BaseResponse> GetAccountsByStatusAsync(AccountStatus status)
    {
        return await ExecuteAsync(async () =>
        {
            var query = "SELECT * FROM accounts WHERE status = @Status::account_status ORDER BY created_at DESC";

            object parameters = new {Status = $"{status}"};

            var entities = await accountRepository.GetAccountsAsync(query, parameters);

            if (entities is not null)
            {
                return entities.Select(i => new AccountDto
                {
                    Id = i.Id,
                    AccountNumber = i.AccountNumber,
                    Balance = i.Balance,
                    Currency = i.Currency,
                    Status = i.Status
                });
            }

            return entities!;
        });
    }
}