using FastEndpoints;
using FluentValidation;
using FraudGuard.Transaction.Domain.Enums;

namespace FraudGuard.Transaction.API.Requests;

public class GetTransactionsRequest
{
    public TransactionFilterKey Key { get; set; }

    public string Value { get; set; } = string.Empty;
}

public class GetTransactionsRequestValidator : Validator<GetTransactionsRequest>
{
    private static readonly string ValidKeys =
    string.Join(", ",
        Enum.GetValues<TransactionFilterKey>()
            .Select(x => $"{x.ToString().ToLowerInvariant()} ({(int)x})"));
    public GetTransactionsRequestValidator()
    {
        RuleFor(i => i.Key)
            .NotNull()
            .WithMessage("key can't be null.")
            .IsInEnum()
            .WithMessage($"key must be one of [{ValidKeys}]");

        RuleFor(i => i.Value)
            .NotNull()
            .WithMessage("value can't be null.")
            .NotEmpty()
            .WithMessage("value can't be empty.");

    }
}