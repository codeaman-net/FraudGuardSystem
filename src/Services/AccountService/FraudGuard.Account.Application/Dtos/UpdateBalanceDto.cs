namespace FraudGuard.Account.Application.Dtos;

public record class UpdateBalanceDto
{
    public Guid Id { get; set; }
    public decimal Balance { get; set; }
}