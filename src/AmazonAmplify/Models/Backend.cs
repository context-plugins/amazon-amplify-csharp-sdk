using System.Text.Json.Serialization;
using AmazonAmplify.Core.Models;

namespace AmazonAmplify.Models;

public record Backend
{
    /// <summary>
    /// The Amazon Resource Name (ARN) for the CloudFormation stack.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stackArn")]
    public string? StackArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
