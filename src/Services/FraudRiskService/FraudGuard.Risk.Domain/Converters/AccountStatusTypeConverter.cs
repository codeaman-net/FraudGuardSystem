using System.Text.Json;
using System.Text.Json.Serialization;
using FraudGuard.Risk.Domain.Enums;

namespace FraudGuard.Risk.Domain.Converters;

public class AccountStatusTypeConverter : JsonConverter<AccountStatus>
{
    public override AccountStatus Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            var value = reader.GetString();

            return value switch
            {
                "1" => AccountStatus.Active,
                "2" => AccountStatus.Blocked,
                "3" => AccountStatus.Suspended,
                "4" => AccountStatus.Frozen,
                _ => AccountStatus.Active
            };
        }

        throw new JsonException($"Unexpected token {reader.TokenType} when parsing AccountStatus");
    }

    public override void Write(Utf8JsonWriter writer, AccountStatus value, JsonSerializerOptions options)
    {
        var jsonValue = value switch
        {
            AccountStatus.Active => "1",
            AccountStatus.Blocked => "2",
            AccountStatus.Suspended => "3",
            AccountStatus.Frozen => "4",
            _ => "1"
        };

        writer.WriteStringValue(jsonValue);
    }
}