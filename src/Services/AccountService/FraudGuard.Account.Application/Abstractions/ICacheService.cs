namespace FraudGuard.Account.Application.Abstractions;

public interface ICacheService
{
    Task<T?> GetAsync<T>(string key) where T : class, new();

    Task RemoveAsync(string key);

    Task SetAsync<T>(string key, T value, TimeSpan? expiration = null) where T : class, new();
}