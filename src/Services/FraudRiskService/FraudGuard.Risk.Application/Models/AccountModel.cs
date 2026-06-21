using System.Text.Json.Serialization;
using FraudGuard.Risk.Domain.Enums;

namespace FraudGuard.Risk.Application.Models;

public record class AccountModel
{
    [JsonPropertyName("accountNumber")]
    public string AccountNumber { get; set; } = string.Empty;

    [JsonPropertyName("currency")]
    public string Currency { get; set; } = string.Empty;

    [JsonPropertyName("balance")]
    public decimal Balance { get; set; }

    [JsonPropertyName("status")]
    public AccountStatus Status { get; set; }
}