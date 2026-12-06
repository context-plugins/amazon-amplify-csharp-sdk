using System.Text.Json.Serialization;
using AmazonAmplify.Core.Models;
using AmazonAmplify.Models.Enums;

namespace AmazonAmplify.Models;

public record WafConfiguration
{
    /// <summary>
    /// The Amazon Resource Name (ARN) for the web ACL associated with an Amplify app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("webAclArn")]
    public string? WebAclArn { get; init; }

    /// <summary>
    /// The status of the process to associate or disassociate a web ACL to an Amplify app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("wafStatus")]
    public WafStatus? WafStatus { get; init; }

    /// <summary>
    /// The reason for the current status of the Firewall configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReason")]
    public string? StatusReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
