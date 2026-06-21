using FastEndpoints;
using FluentValidation;

namespace FraudGuard.Account.API.Requests;

public class GetAccountByIdRequest
{
    [BindFrom("id")]
    public Guid Id { get; set; }
}

public class GetAccountByIdRequestValidator : Validator<GetAccountByIdRequest>
{
    public GetAccountByIdRequestValidator()
    {
        RuleFor(i => i.Id)
            .NotNull()
            .WithMessage("Id can't be null.")
            .NotEmpty()
            .WithMessage("Id can't be empty.");
    }
}