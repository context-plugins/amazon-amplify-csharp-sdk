using System.Text.Json.Serialization;
using AmazonAmplify.Core.Models;

namespace AmazonAmplify.Models;

public record DependentServiceFailureExceptionError
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
