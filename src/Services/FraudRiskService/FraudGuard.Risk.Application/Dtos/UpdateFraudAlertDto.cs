using FraudGuard.Risk.Domain.Enums;

namespace FraudGuard.Risk.Application.Dtos;

public record class UpdateFraudAlertDto
{
    public Guid TransactionId { get; set; }
    public FraudAlertStatus Status { get; set; }
}