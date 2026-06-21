using FastEndpoints;
using FluentValidation;

namespace FraudGuard.Transaction.API.Requests;

public class GetTransactionRequest
{
    [BindFrom("id")]
    public Guid Id { get; set; }
}

public class GetTransactionRequestValidator : Validator<GetTransactionRequest>
{
    public GetTransactionRequestValidator()
    {
        RuleFor(i => i.Id)
            .NotNull()
            .WithMessage("Id cannot be null.")
            .NotEmpty()
            .WithMessage("Id cannot be empty.");
    }
}