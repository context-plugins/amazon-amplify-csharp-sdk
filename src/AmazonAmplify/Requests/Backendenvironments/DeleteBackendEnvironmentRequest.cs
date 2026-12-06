namespace AmazonAmplify.Requests.Backendenvironments;

/// <summary>
/// The inputs of the DeleteBackendEnvironment operation.
/// </summary>
public sealed record DeleteBackendEnvironmentRequest
{
    /// <summary>
    /// The unique ID of an Amplify app.
    /// </summary>
    public required string AppId { get; init; }

    /// <summary>
    /// The name of a backend environment of an Amplify app.
    /// </summary>
    public required string EnvironmentName { get; init; }
}
