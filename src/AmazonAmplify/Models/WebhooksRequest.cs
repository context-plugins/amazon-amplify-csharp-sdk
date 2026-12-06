using System.Text.Json.Serialization;
using AmazonAmplify.Core.Models;

namespace AmazonAmplify.Models;

public record WebhooksRequest
{
    /// <summary>
    /// The name for a branch that is part of an Amplify app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("branchName")]
    public string? BranchName { get; init; }

    /// <summary>
    /// The description for a webhook.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
