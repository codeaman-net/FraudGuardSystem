using FastEndpoints;
using FluentValidation;
using FraudGuard.Transaction.Domain.Enums;

namespace FraudGuard.Transaction.API.Requests;

public class UpdateStatusRequest
{
    [BindFrom("id")]
    public Guid Id { get; set; }

    public TransactionStatus Status { get; set; }
}

public class UpdateStatusRequestValidator : Validator<UpdateStatusRequest>
{
    private static readonly string ValidKeys =
    string.Join(", ",
        Enum.GetValues<TransactionStatus>()
            .Select(x => $"{x.ToString().ToLowerInvariant()} ({(int)x})"));
    public UpdateStatusRequestValidator()
    {
        RuleFor(i => i.Id)
            .NotNull()
            .WithMessage("Id can't be null.")
            .NotEmpty()
            .WithMessage("Id can't be empty.");

        RuleFor(i => i.Status)
            .NotNull()
            .WithMessage("Status can't be null.")
            .IsInEnum()
            .WithMessage($"Status must be one of {ValidKeys}.");
    }
}