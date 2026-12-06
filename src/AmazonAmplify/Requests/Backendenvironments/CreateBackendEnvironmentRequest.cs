using AmazonAmplify.Models;

namespace AmazonAmplify.Requests.Backendenvironments;

/// <summary>
/// The inputs of the CreateBackendEnvironment operation.
/// </summary>
public sealed record CreateBackendEnvironmentRequest
{
    /// <summary>
    /// The unique ID for an Amplify app.
    /// </summary>
    public required string AppId { get; init; }

    public AppsBackendenvironmentsRequest? Body { get; init; }
}
