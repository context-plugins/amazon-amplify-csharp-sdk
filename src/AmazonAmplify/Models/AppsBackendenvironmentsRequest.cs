using System;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Models;

namespace AmazonAmplify.Models;

public record AppsBackendenvironmentsRequest
{
    /// <summary>
    /// The name for the backend environment.
    /// </summary>
    [JsonPropertyName("environmentName")]
    public required string EnvironmentName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The AWS CloudFormation stack name of a backend environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stackName")]
    public string? StackName { get; init; }

    /// <summary>
    /// The name of deployment artifacts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentArtifacts")]
    public string? DeploymentArtifacts { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
