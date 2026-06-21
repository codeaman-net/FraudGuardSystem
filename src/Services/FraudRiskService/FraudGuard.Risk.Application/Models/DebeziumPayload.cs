using System.Text.Json.Serialization;
using FraudGuard.Risk.Domain.Converters;
using FraudGuard.Risk.Domain.Enums;

namespace FraudGuard.Risk.Application.Models;

public class DebeziumPayload<T> where T : class, IPayload, new()
{
    [JsonPropertyName("before")]
    public T? Before { get; set; }

    [JsonPropertyName("after")]
    public T? After { get; set; }

    [JsonConverter(typeof(DebeziumOperationTypeConverter))]
    [JsonPropertyName("op")]
    public DebeziumOperationType Op { get; set; }
}