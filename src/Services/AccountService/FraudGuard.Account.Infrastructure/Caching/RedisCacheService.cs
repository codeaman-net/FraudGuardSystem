using System.Text.Json;
using FraudGuard.Account.Application.Abstractions;
using Microsoft.Extensions.Caching.Distributed;

namespace FraudGuard.Account.Infrastructure.Caching;

public class RedisCacheService(IDistributedCache distributedCache) : ICacheService
{
    public async Task<T?> GetAsync<T>(string key) where T : class, new()
    {
        var cachedValue = await distributedCache.GetStringAsync(key);

        if (!string.IsNullOrEmpty(cachedValue))
        {
            return JsonSerializer.Deserialize<T>(cachedValue);
        }

        return null;
    }

    public async Task RemoveAsync(string key)
    {
        await distributedCache.RemoveAsync(key);
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null) where T : class, new()
    {
        var jsonValue = JsonSerializer.Serialize(value);

        await distributedCache.SetStringAsync(key, jsonValue);
    }
}