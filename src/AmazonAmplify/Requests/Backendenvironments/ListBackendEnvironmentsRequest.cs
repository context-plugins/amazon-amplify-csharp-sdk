namespace AmazonAmplify.Requests.Backendenvironments;

/// <summary>
/// The inputs of the ListBackendEnvironments operation.
/// </summary>
public sealed record ListBackendEnvironmentsRequest
{
    /// <summary>
    /// The unique ID for an Amplify app.
    /// </summary>
    public required string AppId { get; init; }

    /// <summary>
    /// The name of the backend environment
    /// </summary>
    public string? EnvironmentName { get; init; }

    /// <summary>
    /// A pagination token. Set to null to start listing backend environments from the start. If a non-null pagination token is returned in a result, pass its value in here to list more backend environments.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of records to list in a single response.
    /// </summary>
    public int? MaxResults { get; init; }
}
