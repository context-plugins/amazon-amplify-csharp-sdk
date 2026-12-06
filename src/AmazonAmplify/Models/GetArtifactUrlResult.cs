using System;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Models;

namespace AmazonAmplify.Models;

public record GetArtifactUrlResult
{
    /// <summary>
    /// The unique ID for an artifact.
    /// </summary>
    [JsonPropertyName("artifactId")]
    public required string ArtifactId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The presigned URL for the artifact.
    /// </summary>
    [JsonPropertyName("artifactUrl")]
    public required string ArtifactUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
