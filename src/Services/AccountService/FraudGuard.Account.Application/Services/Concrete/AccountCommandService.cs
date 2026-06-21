using FraudGuard.Account.Application.Abstractions;
using FraudGuard.Account.Application.Dtos;
using FraudGuard.Account.Application.Services.Abstract;
using FraudGuard.Account.Application.Services.Cache;
using FraudGuard.Account.Domain;
using FraudGuard.Account.Domain.Enums;
using FraudGuard.Account.Domain.Handlers;
using FraudGuard.Account.Domain.Repositories;

namespace FraudGuard.Account.Application.Services.Concrete;

public class AccountCommandService(IAccountRepository accountRepository, ICacheService cacheService) : ServiceHandler, IAccountCommandService
{
    public async Task<BaseResponse> CreateAccountAsync(CreateAccountDto dto)
    {
        return await ExecuteAsync(async() =>
        {
            return await accountRepository.CreateAccountAsync(dto.Balance, dto.Currency);
        });
    }

    public async Task<BaseResponse> CreditToAccountAsync(UpdateBalanceDto dto)
    {
        return await ExecuteAsync(async() =>
        {
            string query = "SELECT * FROM accounts WHERE id = @Id LIMIT 1";
            object parameters = new
            {
                dto.Id
            };

            var account = await accountRepository.GetAccountAsync(query, parameters);

            if (account is not null)
            {
                account.Credit(dto.Balance);

                var key = CacheKeys.Account($"{account.Id}");

                await cacheService.RemoveAsync(key);

                return await accountRepository.UpdateBalanceAsync(account.Balance, account.Id);
            }

            throw new Exception($"Account with {dto.Id} number not found!");
        });
    }

    public async Task<BaseResponse> DebitFromAccountAsync(UpdateBalanceDto dto)
    {
        return await ExecuteAsync(async() =>
        {
            string query = "SELECT * FROM accounts WHERE id = @Id LIMIT 1";
            object parameters = new
            {
                dto.Id
            };

            var account = await accountRepository.GetAccountAsync(query, parameters);

            if (account is not null)
            {
                account.Debit(dto.Balance);

                var key = CacheKeys.Account($"{account.Id}");

                await cacheService.RemoveAsync(key);
                
                return await accountRepository.UpdateBalanceAsync(account.Balance, account.Id);
            }

            throw new Exception($"Account with {dto.Id} number not found!");
        });
    }

    public async Task<BaseResponse> UpdateStatusAsync(UpdateStatusDto dto)
    {
        return await ExecuteAsync(async () =>
        {
            string query = "SELECT * FROM accounts WHERE id = @Id LIMIT 1";
            object parameters = new
            {
                dto.Id
            };

            var account = await accountRepository.GetAccountAsync(query, parameters);

            if (account is not null)
            {
                switch (dto.Status)
                {
                    case AccountStatus.Blocked:
                        account.Block();
                        break;
                    case AccountStatus.Suspended:
                        account.Suspend();
                        break;
                    case AccountStatus.Frozen:
                        account.Freeze();
                        break;
                    default:
                        break;
                }

                var key = CacheKeys.Account($"{account.Id}");

                await cacheService.RemoveAsync(key);
                
                return await accountRepository.UpdateStatusAsync(account.Status, account.Id);
            }

            throw new Exception($"Account with {dto.Id} number not found!");
        });
    }
}