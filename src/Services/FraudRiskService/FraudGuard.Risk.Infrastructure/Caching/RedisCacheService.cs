using FraudGuard.Risk.Application.Abstractions;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;

namespace FraudGuard.Risk.Infrastructure.Caching;

public class RedisCacheService(IDistributedCache distributedCache) : ICacheService
{
    public async Task<T?> GetAsync<T>(string key) where T : class, new()
    {
        var jsonValue = await distributedCache.GetStringAsync(key);

        if (!string.IsNullOrEmpty(jsonValue))
        {
            return JsonConvert.DeserializeObject<T>(jsonValue);
        }

        return null;
    }
}