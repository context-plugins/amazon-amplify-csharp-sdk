using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Extensions;
using AmazonAmplify.Core.Models;
using AmazonAmplify.Models.Enums;

namespace AmazonAmplify.Models;

public record AppsBranchesRequest
{
    /// <summary>
    /// The name for the branch.
    /// </summary>
    [JsonPropertyName("branchName")]
    public required string BranchName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description for the branch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Describes the current stage for the branch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stage")]
    public StageAppsBranchesRequest? Stage { get; init; }

    /// <summary>
    /// The framework for the branch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("framework")]
    public string? Framework { get; init; }

    /// <summary>
    /// Enables notifications for the branch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableNotification")]
    public bool? EnableNotification { get; init; }

    /// <summary>
    /// Enables auto building for the branch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableAutoBuild")]
    public bool? EnableAutoBuild { get; init; }

    /// <summary>
    /// Specifies whether the skew protection feature is enabled for the branch. Deployment skew protection is available to Amplify applications to eliminate version skew issues between client and servers in web applications. When you apply skew protection to a branch, you can ensure that your clients always interact with the correct version of server-side assets, regardless of when a deployment occurs. For more information about skew protection, see Skew protection for Amplify deployments in the Amplify User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableSkewProtection")]
    public bool? EnableSkewProtection { get; init; }

    /// <summary>
    /// The environment variables for the branch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentVariables")]
    public IReadOnlyDictionary<string, string>? EnvironmentVariables
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The basic authorization credentials for the branch. You must base64-encode the authorization credentials and provide them in the format user:password.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("basicAuthCredentials")]
    public string? BasicAuthCredentials { get; init; }

    /// <summary>
    /// Enables basic authorization for the branch.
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
    /// The tag for the branch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The build specification (build spec) for the branch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("buildSpec")]
    public string? BuildSpec { get; init; }

    /// <summary>
    /// The content Time To Live (TTL) for the website in seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ttl")]
    public string? Ttl { get; init; }

    /// <summary>
    /// The display name for a branch. This is used as the default domain prefix.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; init; }

    /// <summary>
    /// Enables pull request previews for this branch.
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

    /// <summary>
    /// The Amazon Resource Name (ARN) for a backend environment that is part of a Gen 1 Amplify app. This field is available to Amplify Gen 1 apps only where the backend is created using Amplify Studio or the Amplify command line interface (CLI).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("backendEnvironmentArn")]
    public string? BackendEnvironmentArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("backend")]
    public Backend? Backend { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role to assign to a branch of an SSR app. The SSR Compute role allows the Amplify Hosting compute service to securely access specific Amazon Web Services resources based on the role's permissions. For more information about the SSR Compute role, see Adding an SSR Compute role in the Amplify User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("computeRoleArn")]
    public string? ComputeRoleArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AppsBranchesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BranchName.ValueEquals(other.BranchName)
            && Description.ValueEquals(other.Description)
            && Stage.ValueEquals(other.Stage)
            && Framework.ValueEquals(other.Framework)
            && EnableNotification.ValueEquals(other.EnableNotification)
            && EnableAutoBuild.ValueEquals(other.EnableAutoBuild)
            && EnableSkewProtection.ValueEquals(other.EnableSkewProtection)
            && EnvironmentVariables.ValueEquals(other.EnvironmentVariables)
            && BasicAuthCredentials.ValueEquals(other.BasicAuthCredentials)
            && EnableBasicAuth.ValueEquals(other.EnableBasicAuth)
            && EnablePerformanceMode.ValueEquals(other.EnablePerformanceMode)
            && Tags.ValueEquals(other.Tags)
            && BuildSpec.ValueEquals(other.BuildSpec)
            && Ttl.ValueEquals(other.Ttl)
            && DisplayName.ValueEquals(other.DisplayName)
            && EnablePullRequestPreview.ValueEquals(other.EnablePullRequestPreview)
            && PullRequestEnvironmentName.ValueEquals(other.PullRequestEnvironmentName)
            && BackendEnvironmentArn.ValueEquals(other.BackendEnvironmentArn)
            && Backend.ValueEquals(other.Backend)
            && ComputeRoleArn.ValueEquals(other.ComputeRoleArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BranchName);
        hash.AddValue(Description);
        hash.AddValue(Stage);
        hash.AddValue(Framework);
        hash.AddValue(EnableNotification);
        hash.AddValue(EnableAutoBuild);
        hash.AddValue(EnableSkewProtection);
        hash.AddValue(EnvironmentVariables);
        hash.AddValue(BasicAuthCredentials);
        hash.AddValue(EnableBasicAuth);
        hash.AddValue(EnablePerformanceMode);
        hash.AddValue(Tags);
        hash.AddValue(BuildSpec);
        hash.AddValue(Ttl);
        hash.AddValue(DisplayName);
        hash.AddValue(EnablePullRequestPreview);
        hash.AddValue(PullRequestEnvironmentName);
        hash.AddValue(BackendEnvironmentArn);
        hash.AddValue(Backend);
        hash.AddValue(ComputeRoleArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
