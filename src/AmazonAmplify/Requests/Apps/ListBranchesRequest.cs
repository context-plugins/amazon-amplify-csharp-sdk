namespace AmazonAmplify.Requests.Apps;

/// <summary>
/// The inputs of the ListBranches operation.
/// </summary>
public sealed record ListBranchesRequest
{
    /// <summary>
    /// The unique ID for an Amplify app.
    /// </summary>
    public required string AppId { get; init; }

    /// <summary>
    /// A pagination token. Set to null to start listing branches from the start. If a non-null pagination token is returned in a result, pass its value in here to list more branches.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of records to list in a single response.
    /// </summary>
    public int? MaxResults { get; init; }
}
