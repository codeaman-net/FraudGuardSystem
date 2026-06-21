using FastEndpoints;
using FluentValidation;
using FraudGuard.Risk.Domain.Enums;

namespace FraudGuard.Risk.API.Requests;

public class GetFraudAlertsRequest
{
    public FraudAlertFilterKey Key { get; set; }
    
    public string? Value { get; set; }
}

public class GetFraudAlertsRequestValidator : Validator<GetFraudAlertsRequest>
{
    private static readonly string ValidKeys =
    string.Join(", ",
        Enum.GetValues<FraudAlertFilterKey>()
            .Select(x => $"{x.ToString().ToLowerInvariant()} ({(int)x})"));
    public GetFraudAlertsRequestValidator()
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