using FastEndpoints;
using FluentValidation;

namespace FraudGuard.Risk.API.Requests;

public class GetFraudAlertByTransactionRequest
{
    [BindFrom("transactionId")]
    public Guid TransactionId { get; set; }
}

public class GetFraudAlertByTransactionRequestValidator : Validator<GetFraudAlertByTransactionRequest>
{
    public GetFraudAlertByTransactionRequestValidator()
    {
        RuleFor(i => i.TransactionId)
            .NotNull()
            .WithMessage("Transaction number can't be null.")
            .NotEmpty()
            .WithMessage("Transaction number can't be empty.");
    }
}