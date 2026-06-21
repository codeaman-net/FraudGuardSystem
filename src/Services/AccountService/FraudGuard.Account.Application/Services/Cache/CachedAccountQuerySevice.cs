using FraudGuard.Account.Application.Abstractions;
using FraudGuard.Account.Application.Dtos;
using FraudGuard.Account.Application.Services.Abstract;
using FraudGuard.Account.Domain;
using FraudGuard.Account.Domain.Enums;
using FraudGuard.Account.Domain.Handlers;

namespace FraudGuard.Account.Application.Services.Cache;

public class CachedAccountQuerySevice(IAccountQueryService inner, ICacheService cacheService) : ServiceHandler, IAccountQueryService
{
    public async Task<BaseResponse> GetAccountByIdAsync(Guid id)
    {
        return await ExecuteAsync(async () =>
        {
            var key = CacheKeys.Account($"{id}");
            var cachedValue = await cacheService.GetAsync<AccountDto>(key);

            if (cachedValue is not null)
            {
                return cachedValue;
            }

            var response = await inner.GetAccountByIdAsync(id);
            var data = (AccountDto)response.Data!;

            await cacheService.SetAsync(key, data);

            return data!;
        });
    }

    public async Task<BaseResponse> GetAccountsAsync()
    {
        return await inner.GetAccountsAsync();
    }

    public async Task<BaseResponse> GetAccountsByStatusAsync(AccountStatus status)
    {
        return await inner.GetAccountsByStatusAsync(status);
    }
}