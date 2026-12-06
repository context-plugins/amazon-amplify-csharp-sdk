using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Extensions;
using AmazonAmplify.Core.Models;
using AmazonAmplify.Models.Enums;

namespace AmazonAmplify.Models;

public record AppsRequestUpdateApp
{
    /// <summary>
    /// The name for an Amplify app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The description for an Amplify app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The platform for the Amplify app. For a static app, set the platform type to WEB. For a dynamic server-side rendered (SSR) app, set the platform type to WEB_COMPUTE. For an app requiring Amplify Hosting's original SSR support only, set the platform type to WEB_DYNAMIC. If you are deploying an SSG only app with Next.js version 14 or later, you must set the platform type to WEB_COMPUTE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platform")]
    public PlatformAppsRequestUpdateApp? Platform { get; init; }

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
    /// The environment variables for an Amplify app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentVariables")]
    public IReadOnlyDictionary<string, string>? EnvironmentVariables
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Enables branch auto-building for an Amplify app.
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
    /// Enables basic authorization for an Amplify app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableBasicAuth")]
    public bool? EnableBasicAuth { get; init; }

    /// <summary>
    /// The basic authorization credentials for an Amplify app. You must base64-encode the authorization credentials and provide them in the format user:password.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("basicAuthCredentials")]
    public string? BasicAuthCredentials { get; init; }

    /// <summary>
    /// The custom redirect and rewrite rules for an Amplify app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customRules")]
    public IReadOnlyList<CustomRule>? CustomRules { get; init; }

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
    /// Describes the automated branch creation glob patterns for an Amplify app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoBranchCreationPatterns")]
    public IReadOnlyList<string>? AutoBranchCreationPatterns { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoBranchCreationConfig")]
    public AutoBranchCreationConfig? AutoBranchCreationConfig { get; init; }

    /// <summary>
    /// The name of the Git repository for an Amplify app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repository")]
    public string? Repository { get; init; }

    /// <summary>
    /// The OAuth token for a third-party source control system for an Amplify app. The OAuth token is used to create a webhook and a read-only deploy key using SSH cloning. The OAuth token is not stored. Use oauthToken for repository providers other than GitHub, such as Bitbucket or CodeCommit. To authorize access to GitHub as your repository provider, use accessToken. You must specify either oauthToken or accessToken when you update an app. Existing Amplify apps deployed from a GitHub repository using OAuth continue to work with CI/CD. However, we strongly recommend that you migrate these apps to us
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oauthToken")]
    public string? OauthToken { get; init; }

    /// <summary>
    /// The personal access token for a GitHub repository for an Amplify app. The personal access token is used to authorize access to a GitHub repository using the Amplify GitHub App. The token is not stored. Use accessToken for GitHub repositories only. To authorize access to a repository provider such as Bitbucket or CodeCommit, use oauthToken. You must specify either accessToken or oauthToken when you update an app. Existing Amplify apps deployed from a GitHub repository using OAuth continue to work with CI/CD. However, we strongly recommend that you migrate these apps to use the GitHub App. For m
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessToken")]
    public string? AccessToken { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobConfig")]
    public JobConfig? JobConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cacheConfig")]
    public CacheConfig? CacheConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AppsRequestUpdateApp? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Platform.ValueEquals(other.Platform)
            && ComputeRoleArn.ValueEquals(other.ComputeRoleArn)
            && IamServiceRoleArn.ValueEquals(other.IamServiceRoleArn)
            && EnvironmentVariables.ValueEquals(other.EnvironmentVariables)
            && EnableBranchAutoBuild.ValueEquals(other.EnableBranchAutoBuild)
            && EnableBranchAutoDeletion.ValueEquals(other.EnableBranchAutoDeletion)
            && EnableBasicAuth.ValueEquals(other.EnableBasicAuth)
            && BasicAuthCredentials.ValueEquals(other.BasicAuthCredentials)
            && CustomRules.ValueEquals(other.CustomRules)
            && BuildSpec.ValueEquals(other.BuildSpec)
            && CustomHeaders.ValueEquals(other.CustomHeaders)
            && EnableAutoBranchCreation.ValueEquals(other.EnableAutoBranchCreation)
            && AutoBranchCreationPatterns.ValueEquals(other.AutoBranchCreationPatterns)
            && AutoBranchCreationConfig.ValueEquals(other.AutoBranchCreationConfig)
            && Repository.ValueEquals(other.Repository)
            && OauthToken.ValueEquals(other.OauthToken)
            && AccessToken.ValueEquals(other.AccessToken)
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
        hash.AddValue(Platform);
        hash.AddValue(ComputeRoleArn);
        hash.AddValue(IamServiceRoleArn);
        hash.AddValue(EnvironmentVariables);
        hash.AddValue(EnableBranchAutoBuild);
        hash.AddValue(EnableBranchAutoDeletion);
        hash.AddValue(EnableBasicAuth);
        hash.AddValue(BasicAuthCredentials);
        hash.AddValue(CustomRules);
        hash.AddValue(BuildSpec);
        hash.AddValue(CustomHeaders);
        hash.AddValue(EnableAutoBranchCreation);
        hash.AddValue(AutoBranchCreationPatterns);
        hash.AddValue(AutoBranchCreationConfig);
        hash.AddValue(Repository);
        hash.AddValue(OauthToken);
        hash.AddValue(AccessToken);
        hash.AddValue(JobConfig);
        hash.AddValue(CacheConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
