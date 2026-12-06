using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Extensions;
using AmazonAmplify.Core.Models;

namespace AmazonAmplify.Models;

public record CreateDeploymentResult
{
    /// <summary>
    /// The job ID for this deployment. will supply to start deployment api.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobId")]
    public string? JobId { get; init; }

    /// <summary>
    /// When the fileMap argument is provided in the request, fileUploadUrls will contain a map of file names to upload URLs.
    /// </summary>
    [JsonPropertyName("fileUploadUrls")]
    public required IReadOnlyDictionary<string, string> FileUploadUrls
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// When the fileMap argument is not provided in the request, this zipUploadUrl is returned.
    /// </summary>
    [JsonPropertyName("zipUploadUrl")]
    public required string ZipUploadUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateDeploymentResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobId.ValueEquals(other.JobId)
            && FileUploadUrls.ValueEquals(other.FileUploadUrls)
            && ZipUploadUrl.ValueEquals(other.ZipUploadUrl)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobId);
        hash.AddValue(FileUploadUrls);
        hash.AddValue(ZipUploadUrl);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
