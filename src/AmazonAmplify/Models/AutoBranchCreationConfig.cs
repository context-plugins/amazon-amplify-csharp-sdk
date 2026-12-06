using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Extensions;
using AmazonAmplify.Core.Models;
using AmazonAmplify.Models.Enums;

namespace AmazonAmplify.Models;

public record AutoBranchCreationConfig
{
    /// <summary>
    /// Describes the current stage for the autocreated branch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stage")]
    public Stage? Stage { get; init; }

    /// <summary>
    /// The framework for the autocreated branch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("framework")]
    public string? Framework { get; init; }

    /// <summary>
    /// Enables auto building for the autocreated branch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableAutoBuild")]
    public bool? EnableAutoBuild { get; init; }

    /// <summary>
    /// The environment variables for the autocreated branch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentVariables")]
    public IReadOnlyDictionary<string, string>? EnvironmentVariables
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The basic authorization credentials for the autocreated branch. You must base64-encode the authorization credentials and provide them in the format user:password.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("basicAuthCredentials")]
    public string? BasicAuthCredentials { get; init; }

    /// <summary>
    /// Enables basic authorization for the autocreated branch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableBasicAuth")]
    public bool? EnableBasicAuth { get; init; }

    /// <summary>
    /// Enables performance mode for the branch. Performance mode optimizes for faster hosting performance by keeping content cached at the edge for a longer interval. When performance mode is enabled, hosting configuration or code changes can take up to 10 minutes to roll out.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enablePerformanceMode")]
    public bool? EnablePerformanceMode { get; init; }

    /// <summary>
    /// The build specification (build spec) for the autocreated branch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("buildSpec")]
    public string? BuildSpec { get; init; }

    /// <summary>
    /// Enables pull request previews for the autocreated branch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enablePullRequestPreview")]
    public bool? EnablePullRequestPreview { get; init; }

    /// <summary>
    /// The Amplify environment name for the pull request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pullRequestEnvironmentName")]
    public string? PullRequestEnvironmentName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutoBranchCreationConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Stage.ValueEquals(other.Stage)
            && Framework.ValueEquals(other.Framework)
            && EnableAutoBuild.ValueEquals(other.EnableAutoBuild)
            && EnvironmentVariables.ValueEquals(other.EnvironmentVariables)
            && BasicAuthCredentials.ValueEquals(other.BasicAuthCredentials)
            && EnableBasicAuth.ValueEquals(other.EnableBasicAuth)
            && EnablePerformanceMode.ValueEquals(other.EnablePerformanceMode)
            && BuildSpec.ValueEquals(other.BuildSpec)
            && EnablePullRequestPreview.ValueEquals(other.EnablePullRequestPreview)
            && PullRequestEnvironmentName.ValueEquals(other.PullRequestEnvironmentName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Stage);
        hash.AddValue(Framework);
        hash.AddValue(EnableAutoBuild);
        hash.AddValue(EnvironmentVariables);
        hash.AddValue(BasicAuthCredentials);
        hash.AddValue(EnableBasicAuth);
        hash.AddValue(EnablePerformanceMode);
        hash.AddValue(BuildSpec);
        hash.AddValue(EnablePullRequestPreview);
        hash.AddValue(PullRequestEnvironmentName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
