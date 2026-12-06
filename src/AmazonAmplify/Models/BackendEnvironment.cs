using System;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Models;

namespace AmazonAmplify.Models;

public record BackendEnvironment
{
    /// <summary>
    /// The Amazon Resource Name (ARN) for a backend environment that is part of an Amplify app.
    /// </summary>
    [JsonPropertyName("backendEnvironmentArn")]
    public required string BackendEnvironmentArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name for a backend environment that is part of an Amplify app.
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

    /// <summary>
    /// The creation date and time for a backend environment that is part of an Amplify app.
    /// </summary>
    [JsonPropertyName("createTime")]
    public required DateTimeOffset CreateTime { get; init; }

    /// <summary>
    /// The last updated date and time for a backend environment that is part of an Amplify app.
    /// </summary>
    [JsonPropertyName("updateTime")]
    public required DateTimeOffset UpdateTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
