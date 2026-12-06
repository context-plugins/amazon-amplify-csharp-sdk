using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Extensions;
using AmazonAmplify.Core.Models;

namespace AmazonAmplify.Models;

public record ListBackendEnvironmentsResult
{
    /// <summary>
    /// The list of backend environments for an Amplify app.
    /// </summary>
    [JsonPropertyName("backendEnvironments")]
    public required IReadOnlyList<BackendEnvironment> BackendEnvironments
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A pagination token. If a non-null pagination token is returned in a result, pass its value in another request to retrieve more entries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListBackendEnvironmentsResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BackendEnvironments.ValueEquals(other.BackendEnvironments)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BackendEnvironments);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
