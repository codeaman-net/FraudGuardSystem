namespace FraudGuard.Transaction.Application.Dtos;

public record class CreateTransactionDto
{
    public Guid SenderAccountId { get; set; }
    public Guid ReceiverAccountId { get; set; }
    public decimal Amount { get; set; }
    public string? Currency { get; set; }
    public string? ClientIpAddress { get; set; }
}