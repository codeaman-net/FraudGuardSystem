using FastEndpoints;
using FluentValidation;

namespace FraudGuard.Account.API.Requests;

public class UpdateBalanceRequest
{
    [BindFrom("id")]
    public Guid Id { get; set; }

    public decimal Balance { get; set; }
}

public class UpdateBalanceRequestValidator : Validator<UpdateBalanceRequest>
{
    public UpdateBalanceRequestValidator()
    {
        RuleFor(i => i.Id)
            .NotNull()
            .WithMessage("Id can't be null.")
            .NotEmpty()
            .WithMessage("Id can't be empty.");
        
        RuleFor(i => i.Balance)
            .NotNull()
            .WithMessage("Balance can't be null")
            .GreaterThan(0)
            .WithMessage("Balance must be greater than 0 (zero).");
    }
}