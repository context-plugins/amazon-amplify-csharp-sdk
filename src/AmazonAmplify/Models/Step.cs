using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Extensions;
using AmazonAmplify.Core.Models;
using AmazonAmplify.Models.Enums;

namespace AmazonAmplify.Models;

public record Step
{
    /// <summary>
    /// The name of the execution step.
    /// </summary>
    [JsonPropertyName("stepName")]
    public required string StepName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The start date and time of the execution step.
    /// </summary>
    [JsonPropertyName("startTime")]
    public required DateTimeOffset StartTime { get; init; }

    /// <summary>
    /// The status of the execution step.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusStep Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The end date and time of the execution step.
    /// </summary>
    [JsonPropertyName("endTime")]
    public required DateTimeOffset EndTime { get; init; }

    /// <summary>
    /// The URL to the logs for the execution step.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logUrl")]
    public string? LogUrl { get; init; }

    /// <summary>
    /// The URL to the build artifact for the execution step.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("artifactsUrl")]
    public string? ArtifactsUrl { get; init; }

    /// <summary>
    /// The URL to the test artifact for the execution step.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("testArtifactsUrl")]
    public string? TestArtifactsUrl { get; init; }

    /// <summary>
    /// The URL to the test configuration for the execution step.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("testConfigUrl")]
    public string? TestConfigUrl { get; init; }

    /// <summary>
    /// The list of screenshot URLs for the execution step, if relevant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("screenshots")]
    public IReadOnlyDictionary<string, string>? Screenshots
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The reason for the current step status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReason")]
    public string? StatusReason { get; init; }

    /// <summary>
    /// The context for the current step. Includes a build image if the step is build.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("context")]
    public string? Context { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Step? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StepName.ValueEquals(other.StepName)
            && StartTime.ValueEquals(other.StartTime)
            && Status.ValueEquals(other.Status)
            && EndTime.ValueEquals(other.EndTime)
            && LogUrl.ValueEquals(other.LogUrl)
            && ArtifactsUrl.ValueEquals(other.ArtifactsUrl)
            && TestArtifactsUrl.ValueEquals(other.TestArtifactsUrl)
            && TestConfigUrl.ValueEquals(other.TestConfigUrl)
            && Screenshots.ValueEquals(other.Screenshots)
            && StatusReason.ValueEquals(other.StatusReason)
            && Context.ValueEquals(other.Context)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StepName);
        hash.AddValue(StartTime);
        hash.AddValue(Status);
        hash.AddValue(EndTime);
        hash.AddValue(LogUrl);
        hash.AddValue(ArtifactsUrl);
        hash.AddValue(TestArtifactsUrl);
        hash.AddValue(TestConfigUrl);
        hash.AddValue(Screenshots);
        hash.AddValue(StatusReason);
        hash.AddValue(Context);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
