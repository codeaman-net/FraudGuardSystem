using System.Text.Json;
using System.Text.Json.Serialization;
using FraudGuard.Risk.Domain.Enums;

namespace FraudGuard.Risk.Domain.Converters;

public class DebeziumOperationTypeConverter : JsonConverter<DebeziumOperationType>
{
    public override DebeziumOperationType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            var value = reader.GetString();
            return value switch
            {
                "r" => DebeziumOperationType.Read,
                "c" => DebeziumOperationType.Create,
                "u" => DebeziumOperationType.Update,
                "d" => DebeziumOperationType.Delete,
                _ => DebeziumOperationType.Empty
            };
        }

        throw new JsonException($"Unexpected token {reader.TokenType} when parsing DebeziumOperationType");
    }

    public override void Write(
        Utf8JsonWriter writer,
        DebeziumOperationType value,
        JsonSerializerOptions options)
    {
        var jsonValue = value switch
        {
            DebeziumOperationType.Create => "c",
            DebeziumOperationType.Update => "u",
            DebeziumOperationType.Delete => "d",
            DebeziumOperationType.Read => "r",
            _ => string.Empty
        };

        writer.WriteStringValue(jsonValue);
    }
}