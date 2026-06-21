using FastEndpoints;
using FluentValidation;
using FraudGuard.Transaction.Application.Validations.Extensions;

namespace FraudGuard.Transaction.API.Requests;

public class NewTransactionRequest
{
    public Guid SenderAccountId { get; set; }
    public Guid ReceiverAccountId { get; set; }
    public decimal Amount { get; set; }
    public string? Currency { get; set; }
    public string? ClientIpAddress { get; set; }
}

public class NewTransactionRequestValidator : Validator<NewTransactionRequest>
{
    public NewTransactionRequestValidator()
    {
        RuleFor(i => i.SenderAccountId)
            .NotNull()
            .WithMessage("Sender account info can't be null.")
            .NotEmpty()
            .WithMessage("Sender account info can't be empty.");

        RuleFor(i => i.ReceiverAccountId)
            .NotNull()
            .WithMessage("Receiver account info can't be null.")
            .NotEmpty()
            .WithMessage("Receiver account info can't be empty.")
            .NotEqual(i => i.SenderAccountId)
            .WithMessage("Receiver account can't be the same as the Sender account.");

        RuleFor(i => i.ClientIpAddress)
            .NotNull()
            .WithMessage("Client ip address can't be null.")
            .NotEmpty()
            .WithMessage("Client ip address can't be empty.");

        RuleFor(i => i.Amount)
            .NotNull()
            .WithMessage("Amount can't be null.")
            .GreaterThan(0)
            .WithMessage("Amount must be greater than 0 (zero).");

        RuleFor(i => i.Currency!)
            .NotNull()
            .WithMessage("Currency can't be null.")
            .IsIsoCurrency()
            .WithMessage("Enter a valid ISO 4217 currency code.");
    }
}