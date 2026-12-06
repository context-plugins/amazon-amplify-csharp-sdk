using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Extensions;
using AmazonAmplify.Core.Models;
using AmazonAmplify.Models.Enums;

namespace AmazonAmplify.Models;

public record AppsRequest
{
    /// <summary>
    /// The name of the Amplify app.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the Amplify app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The Git repository for the Amplify app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repository")]
    public string? Repository { get; init; }

    /// <summary>
    /// The platform for the Amplify app. For a static app, set the platform type to WEB. For a dynamic server-side rendered (SSR) app, set the platform type to WEB_COMPUTE. For an app requiring Amplify Hosting's original SSR support only, set the platform type to WEB_DYNAMIC. If you are deploying an SSG only app with Next.js version 14 or later, you must set the platform type to WEB_COMPUTE and set the artifacts baseDirectory to .next in the application's build settings. For an example of the build specification settings, see Amplify build settings for a Next.js 14 SSG application in the Amplify Host
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platform")]
    public PlatformAppsRequest? Platform { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role to assign to an SSR app. The SSR Compute role allows the Amplify Hosting compute service to securely access specific Amazon Web Services resources based on the role's permissions. For more information about the SSR Compute role, see Adding an SSR Compute role in the Amplify User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("computeRoleArn")]
    public string? ComputeRoleArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM service role for the Amplify app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iamServiceRoleArn")]
    public string? IamServiceRoleArn { get; init; }

    /// <summary>
    /// The OAuth token for a third-party source control system for an Amplify app. The OAuth token is used to create a webhook and a read-only deploy key using SSH cloning. The OAuth token is not stored. Use oauthToken for repository providers other than GitHub, such as Bitbucket or CodeCommit. To authorize access to GitHub as your repository provider, use accessToken. You must specify either oauthToken or accessToken when you create a new app. Existing Amplify apps deployed from a GitHub repository using OAuth continue to work with CI/CD. However, we strongly recommend that you migrate these apps to
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oauthToken")]
    public string? OauthToken { get; init; }

    /// <summary>
    /// The personal access token for a GitHub repository for an Amplify app. The personal access token is used to authorize access to a GitHub repository using the Amplify GitHub App. The token is not stored. Use accessToken for GitHub repositories only. To authorize access to a repository provider such as Bitbucket or CodeCommit, use oauthToken. You must specify either accessToken or oauthToken when you create a new app. Existing Amplify apps deployed from a GitHub repository using OAuth continue to work with CI/CD. However, we strongly recommend that you migrate these apps to use the GitHub App. Fo
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessToken")]
    public string? AccessToken { get; init; }

    /// <summary>
    /// The environment variables map for an Amplify app. For a list of the environment variables that are accessible to Amplify by default, see Amplify Environment variables in the Amplify Hosting User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentVariables")]
    public IReadOnlyDictionary<string, string>? EnvironmentVariables
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Enables the auto building of branches for an Amplify app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableBranchAutoBuild")]
    public bool? EnableBranchAutoBuild { get; init; }

    /// <summary>
    /// Automatically disconnects a branch in the Amplify console when you delete a branch from your Git repository.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableBranchAutoDeletion")]
    public bool? EnableBranchAutoDeletion { get; init; }

    /// <summary>
    /// Enables basic authorization for an Amplify app. This will apply to all branches that are part of this app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableBasicAuth")]
    public bool? EnableBasicAuth { get; init; }

    /// <summary>
    /// The credentials for basic authorization for an Amplify app. You must base64-encode the authorization credentials and provide them in the format user:password.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("basicAuthCredentials")]
    public string? BasicAuthCredentials { get; init; }

    /// <summary>
    /// The custom rewrite and redirect rules for an Amplify app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customRules")]
    public IReadOnlyList<CustomRule>? CustomRules { get; init; }

    /// <summary>
    /// The tag for an Amplify app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The build specification (build spec) for an Amplify app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("buildSpec")]
    public string? BuildSpec { get; init; }

    /// <summary>
    /// The custom HTTP headers for an Amplify app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customHeaders")]
    public string? CustomHeaders { get; init; }

    /// <summary>
    /// Enables automated branch creation for an Amplify app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableAutoBranchCreation")]
    public bool? EnableAutoBranchCreation { get; init; }

    /// <summary>
    /// The automated branch creation glob patterns for an Amplify app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoBranchCreationPatterns")]
    public IReadOnlyList<string>? AutoBranchCreationPatterns { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoBranchCreationConfig")]
    public AutoBranchCreationConfig? AutoBranchCreationConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobConfig")]
    public JobConfig? JobConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cacheConfig")]
    public CacheConfig? CacheConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AppsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Repository.ValueEquals(other.Repository)
            && Platform.ValueEquals(other.Platform)
            && ComputeRoleArn.ValueEquals(other.ComputeRoleArn)
            && IamServiceRoleArn.ValueEquals(other.IamServiceRoleArn)
            && OauthToken.ValueEquals(other.OauthToken)
            && AccessToken.ValueEquals(other.AccessToken)
            && EnvironmentVariables.ValueEquals(other.EnvironmentVariables)
            && EnableBranchAutoBuild.ValueEquals(other.EnableBranchAutoBuild)
            && EnableBranchAutoDeletion.ValueEquals(other.EnableBranchAutoDeletion)
            && EnableBasicAuth.ValueEquals(other.EnableBasicAuth)
            && BasicAuthCredentials.ValueEquals(other.BasicAuthCredentials)
            && CustomRules.ValueEquals(other.CustomRules)
            && Tags.ValueEquals(other.Tags)
            && BuildSpec.ValueEquals(other.BuildSpec)
            && CustomHeaders.ValueEquals(other.CustomHeaders)
            && EnableAutoBranchCreation.ValueEquals(other.EnableAutoBranchCreation)
            && AutoBranchCreationPatterns.ValueEquals(other.AutoBranchCreationPatterns)
            && AutoBranchCreationConfig.ValueEquals(other.AutoBranchCreationConfig)
            && JobConfig.ValueEquals(other.JobConfig)
            && CacheConfig.ValueEquals(other.CacheConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Repository);
        hash.AddValue(Platform);
        hash.AddValue(ComputeRoleArn);
        hash.AddValue(IamServiceRoleArn);
        hash.AddValue(OauthToken);
        hash.AddValue(AccessToken);
        hash.AddValue(EnvironmentVariables);
        hash.AddValue(EnableBranchAutoBuild);
        hash.AddValue(EnableBranchAutoDeletion);
        hash.AddValue(EnableBasicAuth);
        hash.AddValue(BasicAuthCredentials);
        hash.AddValue(CustomRules);
        hash.AddValue(Tags);
        hash.AddValue(BuildSpec);
        hash.AddValue(CustomHeaders);
        hash.AddValue(EnableAutoBranchCreation);
        hash.AddValue(AutoBranchCreationPatterns);
        hash.AddValue(AutoBranchCreationConfig);
        hash.AddValue(JobConfig);
        hash.AddValue(CacheConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
