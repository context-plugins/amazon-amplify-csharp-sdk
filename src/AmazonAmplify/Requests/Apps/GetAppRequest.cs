namespace AmazonAmplify.Requests.Apps;

/// <summary>
/// The inputs of the GetApp operation.
/// </summary>
public sealed record GetAppRequest
{
    /// <summary>
    /// The unique ID for an Amplify app.
    /// </summary>
    public required string AppId { get; init; }
}
