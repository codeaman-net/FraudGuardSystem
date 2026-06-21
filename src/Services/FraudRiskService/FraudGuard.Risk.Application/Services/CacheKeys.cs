namespace FraudGuard.Risk.Application.Services;

public static class CacheKeys
{
    public static string Account(string accountNumber = "*") => $"account:{accountNumber}";
}