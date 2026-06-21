using FraudGuard.Account.Domain.Enums;

namespace FraudGuard.Account.Application.Dtos;

public record class UpdateStatusDto
{
    public Guid Id { get; set; }
    public AccountStatus Status { get; set; }
}