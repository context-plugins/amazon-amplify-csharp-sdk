using System;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Models;

namespace AmazonAmplify.Models;

public record StartDeploymentResult
{
    [JsonPropertyName("jobSummary")]
    public required JobSummary JobSummary
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
