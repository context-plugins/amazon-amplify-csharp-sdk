namespace AmazonAmplify.Requests.Backendenvironments;

/// <summary>
/// The inputs of the GetBackendEnvironment operation.
/// </summary>
public sealed record GetBackendEnvironmentRequest
{
    /// <summary>
    /// The unique id for an Amplify app.
    /// </summary>
    public required string AppId { get; init; }

    /// <summary>
    /// The name for the backend environment.
    /// </summary>
    public required string EnvironmentName { get; init; }
}
