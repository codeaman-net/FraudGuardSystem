namespace FraudGuard.Account.Application.Dtos;

public record class CreateAccountDto
{
    public decimal Balance { get; set; }
    public string Currency { get; set; } = string.Empty;
}