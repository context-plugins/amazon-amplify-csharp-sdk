namespace AmazonAmplify.Requests.Apps;

/// <summary>
/// The inputs of the ListApps operation.
/// </summary>
public sealed record ListAppsRequest
{
    /// <summary>
    /// A pagination token. If non-null, the pagination token is returned in a result. Pass its value in another request to retrieve more entries.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of records to list in a single response.
    /// </summary>
    public int? MaxResults { get; init; }
}
