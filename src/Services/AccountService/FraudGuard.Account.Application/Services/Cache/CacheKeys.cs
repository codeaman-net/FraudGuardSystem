namespace FraudGuard.Account.Application.Services.Cache;

public static class CacheKeys
{
    public static string Account(string accountNumber = "*") => $"account:{accountNumber}";
}