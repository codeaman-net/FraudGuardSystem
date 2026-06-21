namespace FraudGuard.Risk.Application.Abstractions;

public interface ICacheService
{
    Task<T?> GetAsync<T>(string key) where T : class, new();
}