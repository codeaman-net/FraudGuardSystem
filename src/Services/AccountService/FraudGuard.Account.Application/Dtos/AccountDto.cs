using System.Text.Json.Serialization;
using FraudGuard.Account.Domain.Enums;

namespace FraudGuard.Account.Application.Dtos;

public record class AccountDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("accountNumber")]
    public string AccountNumber { get; set; } = string.Empty;

    [JsonPropertyName("currency")]
    public string Currency { get; set; } = string.Empty;

    [JsonPropertyName("balance")]
    public decimal Balance { get; set; }

    [JsonPropertyName("status")]
    public AccountStatus Status { get; set; }
}