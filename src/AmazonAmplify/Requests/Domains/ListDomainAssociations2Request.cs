namespace AmazonAmplify.Requests.Domains;

/// <summary>
/// The inputs of the ListDomainAssociations2 operation.
/// </summary>
public sealed record ListDomainAssociations2Request
{
    /// <summary>
    /// The unique ID for an Amplify app.
    /// </summary>
    public required string AppId { get; init; }

    /// <summary>
    /// A pagination token. Set to null to start listing apps from the start. If non-null, a pagination token is returned in a result. Pass its value in here to list more projects.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of records to list in a single response.
    /// </summary>
    public int? MaxResults { get; init; }
}
