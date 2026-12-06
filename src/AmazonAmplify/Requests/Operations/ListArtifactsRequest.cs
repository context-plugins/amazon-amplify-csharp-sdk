namespace AmazonAmplify.Requests.Operations;

/// <summary>
/// The inputs of the ListArtifacts operation.
/// </summary>
public sealed record ListArtifactsRequest
{
    /// <summary>
    /// The unique ID for an Amplify app.
    /// </summary>
    public required string AppId { get; init; }

    /// <summary>
    /// The name of a branch that is part of an Amplify app.
    /// </summary>
    public required string BranchName { get; init; }

    /// <summary>
    /// The unique ID for a job.
    /// </summary>
    public required string JobId { get; init; }

    /// <summary>
    /// A pagination token. Set to null to start listing artifacts from start. If a non-null pagination token is returned in a result, pass its value in here to list more artifacts.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of records to list in a single response.
    /// </summary>
    public int? MaxResults { get; init; }
}
