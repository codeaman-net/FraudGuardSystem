using FastEndpoints;
using FluentValidation;
using FraudGuard.Account.Domain.Enums;

namespace FraudGuard.Account.API.Requests;

public class GetAccountsRequest
{
    public AccountFilterKey Key { get; set; }
    public string Value { get; set; } = string.Empty;
}

public class GetAccountsRequestValidator : Validator<GetAccountsRequest>
{
    private static readonly string ValidKeys =
    string.Join(", ",
        Enum.GetValues<AccountFilterKey>()
            .Select(x => $"{x.ToString().ToLowerInvariant()} ({(int)x})"));
    public GetAccountsRequestValidator()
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