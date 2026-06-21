namespace FraudGuard.Risk.Application.Dtos;

public record class CreateHistoricalTransactionDto
{
    public Guid TransactionId { get; set; }
    public Guid SenderAccountId { get; set; }
    public Guid ReceiverAccountId { get; set; }
    public decimal Amount { get; set; }    
    public string? Currency { get; set; }
    public string? ClientIpAddress { get; set; }
    public DateTime MadeAt { get; set; }
}