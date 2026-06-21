using System.Text.Json.Serialization;
using FraudGuard.Account.Domain.Enums;

namespace FraudGuard.Account.Domain.Entities;

public class Account : IEntity
{
    [JsonPropertyName("id")]
    public Guid Id { get; private set; }

    [JsonPropertyName("accontNumber")]
    public string AccountNumber { get; private set; } = string.Empty;

    [JsonPropertyName("balance")]
    public decimal Balance { get; private set; }

    [JsonPropertyName("currency")]
    public string Currency { get; private set; } = string.Empty;

    [JsonPropertyName("status")]
    public AccountStatus Status { get; private set; }

    public Account(){}

    public void Debit(decimal amount)
    {
        if (Status is not AccountStatus.Active)
            throw new Exception($"Account with {Id} is {Status.ToString().ToLowerInvariant()}.");

        if (amount > Balance)
            throw new Exception($"Insufficent funds for account with {Id}.");

        Balance -= amount;
    }

    public void Credit(decimal amount)
    {
        if (Status is AccountStatus.Suspended)
            throw new Exception($"Account with {Id} is suspended.");
        
        Balance += amount;
    }

    public void Block()
    {
        Status = AccountStatus.Blocked;
    }

    public void Suspend()
    {
        Status = AccountStatus.Suspended;
    }

    public void Freeze()
    {
        Status = AccountStatus.Frozen;
    }
}