using AmazonAmplify.Models;

namespace AmazonAmplify.Requests.Apps;

/// <summary>
/// The inputs of the UpdateApp operation.
/// </summary>
public sealed record UpdateAppRequest
{
    /// <summary>
    /// The unique ID for an Amplify app.
    /// </summary>
    public required string AppId { get; init; }

    public AppsRequestUpdateApp? Body { get; init; }
}
