using FastEndpoints;
using FluentValidation;
using FraudGuard.Account.Application.Validations.Extensions;

namespace FraudGuard.Account.API.Requests;

public class NewAccountRequest
{
    public decimal Balance { get; set; }

    public string? Currency { get; set; }
}

public class NewAccountRequestValidator : Validator<NewAccountRequest>
{
    public NewAccountRequestValidator()
    {
        RuleFor(i => i.Balance)
            .NotNull()
            .WithMessage("Balance can't be null.")
            .GreaterThan(0)
            .WithMessage("Balance must be greater than 0 (zero).");

        RuleFor(i => i.Currency!)
            .NotNull()
            .WithMessage("Currency can't be null.")
            .IsIsoCurrency()
            .WithMessage("Enter a valid ISO 4217 currency code.");
    }
}