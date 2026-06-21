using System.Text.Json;
using System.Text.Json.Serialization;
using FraudGuard.Risk.Domain.Enums;

namespace FraudGuard.Risk.Domain.Converters;

public class TransactionStatusTypeConverter : JsonConverter<TransactionStatus>
{
    public override TransactionStatus Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            var value = reader.GetString();

            return value switch
            {
                "Pending" => TransactionStatus.Pending,
                "Completed" => TransactionStatus.Completed,
                "Failed" => TransactionStatus.Failed,
                _ => TransactionStatus.Pending
            };
        }

        throw new JsonException($"Unexpected token {reader.TokenType} when parsing TransactionStatus");
    }

    public override void Write(Utf8JsonWriter writer, TransactionStatus value, JsonSerializerOptions options)
    {
        var jsonValue = value switch
        {
            TransactionStatus.Pending => "Pending",
            TransactionStatus.Completed => "Completed",
            TransactionStatus.Failed => "Failed",
            _ => "Pending"
        };

        writer.WriteStringValue(jsonValue);
    }
}