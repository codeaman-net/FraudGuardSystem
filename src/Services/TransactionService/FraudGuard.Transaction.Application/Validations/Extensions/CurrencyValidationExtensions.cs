using System.Globalization;
using FluentValidation;

namespace FraudGuard.Transaction.Application.Validations.Extensions;

public static class CurrencyValidationExtensions
{
    private static readonly HashSet<string?> CurrencyCodes =
        CultureInfo.GetCultures(CultureTypes.SpecificCultures)
            .Select(c =>
            {
                try
                {
                    return new RegionInfo(c.Name).ISOCurrencySymbol;
                }
                catch
                {
                    return null;
                }
            })
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

    public static IRuleBuilderOptions<T, string> IsIsoCurrency<T>(
        this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder.Must(code =>
            !string.IsNullOrWhiteSpace(code) &&
            CurrencyCodes.Contains(code));
    }
}