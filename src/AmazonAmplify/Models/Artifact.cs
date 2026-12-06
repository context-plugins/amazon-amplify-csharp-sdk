using System;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Models;

namespace AmazonAmplify.Models;

public record Artifact
{
    /// <summary>
    /// The file name for the artifact.
    /// </summary>
    [JsonPropertyName("artifactFileName")]
    public required string ArtifactFileName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique ID for the artifact.
    /// </summary>
    [JsonPropertyName("artifactId")]
    public required string ArtifactId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
