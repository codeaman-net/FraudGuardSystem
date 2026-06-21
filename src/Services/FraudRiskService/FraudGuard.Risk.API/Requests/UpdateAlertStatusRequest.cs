using FastEndpoints;
using FluentValidation;
using FraudGuard.Risk.Domain.Enums;

namespace FraudGuard.Risk.API.Requests;

public class UpdateAlertStatusRequest
{
    [BindFrom("transactionId")]
    public Guid TransactionId { get; set; }
    public FraudAlertStatus Status { get; set; }
}

public class UpdateAlertStatusRequestValidator : Validator<UpdateAlertStatusRequest>
{
    private static readonly string ValidKeys =
    string.Join(", ",
        Enum.GetValues<FraudAlertStatus>()
            .Select(x => $"{x.ToString().ToLowerInvariant()} ({(int)x})"));
    public UpdateAlertStatusRequestValidator()
    {
        RuleFor(i => i.TransactionId)
            .NotNull()
            .WithMessage("Transaction number can't be null.")
            .NotEmpty()
            .WithMessage("Transaction number can't be empty.");

        RuleFor(i => i.Status)
            .NotNull()
            .WithMessage("Status can't be null.")
            .IsInEnum()
            .WithMessage($"Status must be one of [{ValidKeys}]");
    }
}