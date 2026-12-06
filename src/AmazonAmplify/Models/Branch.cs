using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Extensions;
using AmazonAmplify.Core.Models;
using AmazonAmplify.Models.Enums;

namespace AmazonAmplify.Models;

public record Branch
{
    /// <summary>
    /// The Amazon Resource Name (ARN) for a branch that is part of an Amplify app.
    /// </summary>
    [JsonPropertyName("branchArn")]
    public required string BranchArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name for the branch that is part of an Amplify app.
    /// </summary>
    [JsonPropertyName("branchName")]
    public required string BranchName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description for the branch that is part of an Amplify app.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The tag for the branch of an Amplify app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The current stage for the branch that is part of an Amplify app.
    /// </summary>
    [JsonPropertyName("stage")]
    public required StageBranch Stage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The display name for the branch. This is used as the default domain prefix.
    /// </summary>
    [JsonPropertyName("displayName")]
    public required string DisplayName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Enables notifications for a branch that is part of an Amplify app.
    /// </summary>
    [JsonPropertyName("enableNotification")]
    public required bool EnableNotification { get; init; }

    /// <summary>
    /// A timestamp of when Amplify created the branch.
    /// </summary>
    [JsonPropertyName("createTime")]
    public required DateTimeOffset CreateTime { get; init; }

    /// <summary>
    /// A timestamp for the last updated time for a branch.
    /// </summary>
    [JsonPropertyName("updateTime")]
    public required DateTimeOffset UpdateTime { get; init; }

    /// <summary>
    /// The environment variables specific to a branch of an Amplify app.
    /// </summary>
    [JsonPropertyName("environmentVariables")]
    public required IReadOnlyDictionary<string, string> EnvironmentVariables
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Enables auto-building on push for a branch of an Amplify app.
    /// </summary>
    [JsonPropertyName("enableAutoBuild")]
    public required bool EnableAutoBuild { get; init; }

    /// <summary>
    /// Specifies whether the skew protection feature is enabled for the branch. Deployment skew protection is available to Amplify applications to eliminate version skew issues between client and servers in web applications. When you apply skew protection to a branch, you can ensure that your clients always interact with the correct version of server-side assets, regardless of when a deployment occurs. For more information about skew protection, see Skew protection for Amplify deployments in the Amplify User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableSkewProtection")]
    public bool? EnableSkewProtection { get; init; }

    /// <summary>
    /// The custom domains for a branch of an Amplify app.
    /// </summary>
    [JsonPropertyName("customDomains")]
    public required IReadOnlyList<string> CustomDomains
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The framework for a branch of an Amplify app.
    /// </summary>
    [JsonPropertyName("framework")]
    public required string Framework
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the active job for a branch of an Amplify app.
    /// </summary>
    [JsonPropertyName("activeJobId")]
    public required string ActiveJobId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The total number of jobs that are part of an Amplify app.
    /// </summary>
    [JsonPropertyName("totalNumberOfJobs")]
    public required string TotalNumberOfJobs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Enables basic authorization for a branch of an Amplify app.
    /// </summary>
    [JsonPropertyName("enableBasicAuth")]
    public required bool EnableBasicAuth { get; init; }

    /// <summary>
    /// Enables performance mode for the branch. Performance mode optimizes for faster hosting performance by keeping content cached at the edge for a longer interval. When performance mode is enabled, hosting configuration or code changes can take up to 10 minutes to roll out.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enablePerformanceMode")]
    public bool? EnablePerformanceMode { get; init; }

    /// <summary>
    /// The thumbnail URL for the branch of an Amplify app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thumbnailUrl")]
    public string? ThumbnailUrl { get; init; }

    /// <summary>
    /// The basic authorization credentials for a branch of an Amplify app. You must base64-encode the authorization credentials and provide them in the format user:password.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("basicAuthCredentials")]
    public string? BasicAuthCredentials { get; init; }

    /// <summary>
    /// The build specification (build spec) content for the branch of an Amplify app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("buildSpec")]
    public string? BuildSpec { get; init; }

    /// <summary>
    /// The content Time to Live (TTL) for the website in seconds.
    /// </summary>
    [JsonPropertyName("ttl")]
    public required string Ttl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of custom resources that are linked to this branch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("associatedResources")]
    public IReadOnlyList<string>? AssociatedResources { get; init; }

    /// <summary>
    /// Enables pull request previews for the branch.
    /// </summary>
    [JsonPropertyName("enablePullRequestPreview")]
    public required bool EnablePullRequestPreview { get; init; }

    /// <summary>
    /// The Amplify environment name for the pull request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pullRequestEnvironmentName")]
    public string? PullRequestEnvironmentName { get; init; }

    /// <summary>
    /// The destination branch if the branch is a pull request branch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destinationBranch")]
    public string? DestinationBranch { get; init; }

    /// <summary>
    /// The source branch if the branch is a pull request branch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceBranch")]
    public string? SourceBranch { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for a backend environment that is part of an Amplify app. This property is available to Amplify Gen 1 apps only. When you deploy an application with Amplify Gen 2, you provision the app's backend infrastructure using Typescript code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("backendEnvironmentArn")]
    public string? BackendEnvironmentArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("backend")]
    public Backend? Backend { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role for a branch of an SSR app. The Compute role allows the Amplify Hosting compute service to securely access specific Amazon Web Services resources based on the role's permissions. For more information about the SSR Compute role, see Adding an SSR Compute role in the Amplify User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("computeRoleArn")]
    public string? ComputeRoleArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Branch? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BranchArn.ValueEquals(other.BranchArn)
            && BranchName.ValueEquals(other.BranchName)
            && Description.ValueEquals(other.Description)
            && Tags.ValueEquals(other.Tags)
            && Stage.ValueEquals(other.Stage)
            && DisplayName.ValueEquals(other.DisplayName)
            && EnableNotification.ValueEquals(other.EnableNotification)
            && CreateTime.ValueEquals(other.CreateTime)
            && UpdateTime.ValueEquals(other.UpdateTime)
            && EnvironmentVariables.ValueEquals(other.EnvironmentVariables)
            && EnableAutoBuild.ValueEquals(other.EnableAutoBuild)
            && EnableSkewProtection.ValueEquals(other.EnableSkewProtection)
            && CustomDomains.ValueEquals(other.CustomDomains)
            && Framework.ValueEquals(other.Framework)
            && ActiveJobId.ValueEquals(other.ActiveJobId)
            && TotalNumberOfJobs.ValueEquals(other.TotalNumberOfJobs)
            && EnableBasicAuth.ValueEquals(other.EnableBasicAuth)
            && EnablePerformanceMode.ValueEquals(other.EnablePerformanceMode)
            && ThumbnailUrl.ValueEquals(other.ThumbnailUrl)
            && BasicAuthCredentials.ValueEquals(other.BasicAuthCredentials)
            && BuildSpec.ValueEquals(other.BuildSpec)
            && Ttl.ValueEquals(other.Ttl)
            && AssociatedResources.ValueEquals(other.AssociatedResources)
            && EnablePullRequestPreview.ValueEquals(other.EnablePullRequestPreview)
            && PullRequestEnvironmentName.ValueEquals(other.PullRequestEnvironmentName)
            && DestinationBranch.ValueEquals(other.DestinationBranch)
            && SourceBranch.ValueEquals(other.SourceBranch)
            && BackendEnvironmentArn.ValueEquals(other.BackendEnvironmentArn)
            && Backend.ValueEquals(other.Backend)
            && ComputeRoleArn.ValueEquals(other.ComputeRoleArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BranchArn);
        hash.AddValue(BranchName);
        hash.AddValue(Description);
        hash.AddValue(Tags);
        hash.AddValue(Stage);
        hash.AddValue(DisplayName);
        hash.AddValue(EnableNotification);
        hash.AddValue(CreateTime);
        hash.AddValue(UpdateTime);
        hash.AddValue(EnvironmentVariables);
        hash.AddValue(EnableAutoBuild);
        hash.AddValue(EnableSkewProtection);
        hash.AddValue(CustomDomains);
        hash.AddValue(Framework);
        hash.AddValue(ActiveJobId);
        hash.AddValue(TotalNumberOfJobs);
        hash.AddValue(EnableBasicAuth);
        hash.AddValue(EnablePerformanceMode);
        hash.AddValue(ThumbnailUrl);
        hash.AddValue(BasicAuthCredentials);
        hash.AddValue(BuildSpec);
        hash.AddValue(Ttl);
        hash.AddValue(AssociatedResources);
        hash.AddValue(EnablePullRequestPreview);
        hash.AddValue(PullRequestEnvironmentName);
        hash.AddValue(DestinationBranch);
        hash.AddValue(SourceBranch);
        hash.AddValue(BackendEnvironmentArn);
        hash.AddValue(Backend);
        hash.AddValue(ComputeRoleArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
