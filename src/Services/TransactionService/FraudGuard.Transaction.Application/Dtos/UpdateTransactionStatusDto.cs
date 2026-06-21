using FraudGuard.Transaction.Domain.Enums;

namespace FraudGuard.Transaction.Application.Dtos;

public record class UpdateTransactionStatusDto
{
    public Guid Id { get; set; }
    public TransactionStatus Status { get; set; }
}