using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Extensions;
using AmazonAmplify.Core.Models;
using AmazonAmplify.Models.Enums;

namespace AmazonAmplify.Models;

public record App
{
    /// <summary>
    /// The unique ID of the Amplify app.
    /// </summary>
    [JsonPropertyName("appId")]
    public required string AppId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Amplify app.
    /// </summary>
    [JsonPropertyName("appArn")]
    public required string AppArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name for the Amplify app.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The tag for the Amplify app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The description for the Amplify app.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Git repository for the Amplify app.
    /// </summary>
    [JsonPropertyName("repository")]
    public required string Repository
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The platform for the Amplify app. For a static app, set the platform type to WEB. For a dynamic server-side rendered (SSR) app, set the platform type to WEB_COMPUTE. For an app requiring Amplify Hosting's original SSR support only, set the platform type to WEB_DYNAMIC. If you are deploying an SSG only app with Next.js 14 or later, you must use the platform type WEB_COMPUTE.
    /// </summary>
    [JsonPropertyName("platform")]
    public required Platform Platform
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A timestamp of when Amplify created the application.
    /// </summary>
    [JsonPropertyName("createTime")]
    public required DateTimeOffset CreateTime { get; init; }

    /// <summary>
    /// A timestamp of when Amplify updated the application.
    /// </summary>
    [JsonPropertyName("updateTime")]
    public required DateTimeOffset UpdateTime { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role for an SSR app. The Compute role allows the Amplify Hosting compute service to securely access specific Amazon Web Services resources based on the role's permissions. For more information about the SSR Compute role, see Adding an SSR Compute role in the Amplify User Guide.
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
    /// The environment variables for the Amplify app. For a list of the environment variables that are accessible to Amplify by default, see Amplify Environment variables in the Amplify Hosting User Guide.
    /// </summary>
    [JsonPropertyName("environmentVariables")]
    public required IReadOnlyDictionary<string, string> EnvironmentVariables
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// The default domain for the Amplify app.
    /// </summary>
    [JsonPropertyName("defaultDomain")]
    public required string DefaultDomain
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Enables the auto-building of branches for the Amplify app.
    /// </summary>
    [JsonPropertyName("enableBranchAutoBuild")]
    public required bool EnableBranchAutoBuild { get; init; }

    /// <summary>
    /// Automatically disconnect a branch in the Amplify console when you delete a branch from your Git repository.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableBranchAutoDeletion")]
    public bool? EnableBranchAutoDeletion { get; init; }

    /// <summary>
    /// Enables basic authorization for the Amplify app's branches.
    /// </summary>
    [JsonPropertyName("enableBasicAuth")]
    public required bool EnableBasicAuth { get; init; }

    /// <summary>
    /// The basic authorization credentials for branches for the Amplify app. You must base64-encode the authorization credentials and provide them in the format user:password.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("basicAuthCredentials")]
    public string? BasicAuthCredentials { get; init; }

    /// <summary>
    /// Describes the custom redirect and rewrite rules for the Amplify app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customRules")]
    public IReadOnlyList<CustomRule>? CustomRules { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("productionBranch")]
    public ProductionBranch? ProductionBranch { get; init; }

    /// <summary>
    /// Describes the content of the build specification (build spec) for the Amplify app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("buildSpec")]
    public string? BuildSpec { get; init; }

    /// <summary>
    /// Describes the custom HTTP headers for the Amplify app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customHeaders")]
    public string? CustomHeaders { get; init; }

    /// <summary>
    /// Enables automated branch creation for the Amplify app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableAutoBranchCreation")]
    public bool? EnableAutoBranchCreation { get; init; }

    /// <summary>
    /// Describes the automated branch creation glob patterns for the Amplify app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoBranchCreationPatterns")]
    public IReadOnlyList<string>? AutoBranchCreationPatterns { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoBranchCreationConfig")]
    public AutoBranchCreationConfig? AutoBranchCreationConfig { get; init; }

    /// <summary>
    /// This is for internal use. The Amplify service uses this parameter to specify the authentication protocol to use to access the Git repository for an Amplify app. Amplify specifies TOKEN for a GitHub repository, SIGV4 for an Amazon Web Services CodeCommit repository, and SSH for GitLab and Bitbucket repositories.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repositoryCloneMethod")]
    public RepositoryCloneMethod? RepositoryCloneMethod { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cacheConfig")]
    public CacheConfig? CacheConfig { get; init; }

    /// <summary>
    /// A timestamp of when Amplify created the webhook in your Git repository.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("webhookCreateTime")]
    public DateTimeOffset? WebhookCreateTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("wafConfiguration")]
    public WafConfiguration? WafConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobConfig")]
    public JobConfig? JobConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(App? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AppId.ValueEquals(other.AppId)
            && AppArn.ValueEquals(other.AppArn)
            && Name.ValueEquals(other.Name)
            && Tags.ValueEquals(other.Tags)
            && Description.ValueEquals(other.Description)
            && Repository.ValueEquals(other.Repository)
            && Platform.ValueEquals(other.Platform)
            && CreateTime.ValueEquals(other.CreateTime)
            && UpdateTime.ValueEquals(other.UpdateTime)
            && ComputeRoleArn.ValueEquals(other.ComputeRoleArn)
            && IamServiceRoleArn.ValueEquals(other.IamServiceRoleArn)
            && EnvironmentVariables.ValueEquals(other.EnvironmentVariables)
            && DefaultDomain.ValueEquals(other.DefaultDomain)
            && EnableBranchAutoBuild.ValueEquals(other.EnableBranchAutoBuild)
            && EnableBranchAutoDeletion.ValueEquals(other.EnableBranchAutoDeletion)
            && EnableBasicAuth.ValueEquals(other.EnableBasicAuth)
            && BasicAuthCredentials.ValueEquals(other.BasicAuthCredentials)
            && CustomRules.ValueEquals(other.CustomRules)
            && ProductionBranch.ValueEquals(other.ProductionBranch)
            && BuildSpec.ValueEquals(other.BuildSpec)
            && CustomHeaders.ValueEquals(other.CustomHeaders)
            && EnableAutoBranchCreation.ValueEquals(other.EnableAutoBranchCreation)
            && AutoBranchCreationPatterns.ValueEquals(other.AutoBranchCreationPatterns)
            && AutoBranchCreationConfig.ValueEquals(other.AutoBranchCreationConfig)
            && RepositoryCloneMethod.ValueEquals(other.RepositoryCloneMethod)
            && CacheConfig.ValueEquals(other.CacheConfig)
            && WebhookCreateTime.ValueEquals(other.WebhookCreateTime)
            && WafConfiguration.ValueEquals(other.WafConfiguration)
            && JobConfig.ValueEquals(other.JobConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AppId);
        hash.AddValue(AppArn);
        hash.AddValue(Name);
        hash.AddValue(Tags);
        hash.AddValue(Description);
        hash.AddValue(Repository);
        hash.AddValue(Platform);
        hash.AddValue(CreateTime);
        hash.AddValue(UpdateTime);
        hash.AddValue(ComputeRoleArn);
        hash.AddValue(IamServiceRoleArn);
        hash.AddValue(EnvironmentVariables);
        hash.AddValue(DefaultDomain);
        hash.AddValue(EnableBranchAutoBuild);
        hash.AddValue(EnableBranchAutoDeletion);
        hash.AddValue(EnableBasicAuth);
        hash.AddValue(BasicAuthCredentials);
        hash.AddValue(CustomRules);
        hash.AddValue(ProductionBranch);
        hash.AddValue(BuildSpec);
        hash.AddValue(CustomHeaders);
        hash.AddValue(EnableAutoBranchCreation);
        hash.AddValue(AutoBranchCreationPatterns);
        hash.AddValue(AutoBranchCreationConfig);
        hash.AddValue(RepositoryCloneMethod);
        hash.AddValue(CacheConfig);
        hash.AddValue(WebhookCreateTime);
        hash.AddValue(WafConfiguration);
        hash.AddValue(JobConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
