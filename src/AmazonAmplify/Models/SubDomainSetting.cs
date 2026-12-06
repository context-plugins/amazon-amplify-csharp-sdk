using System;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Models;

namespace AmazonAmplify.Models;

public record SubDomainSetting
{
    /// <summary>
    /// The prefix setting for the subdomain.
    /// </summary>
    [JsonPropertyName("prefix")]
    public required string Prefix
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The branch name setting for the subdomain.
    /// </summary>
    [JsonPropertyName("branchName")]
    public required string BranchName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
