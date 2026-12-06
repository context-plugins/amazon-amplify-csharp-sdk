namespace AmazonAmplify.Requests.Apps;

/// <summary>
/// The inputs of the DeleteApp operation.
/// </summary>
public sealed record DeleteAppRequest
{
    /// <summary>
    /// The unique ID for an Amplify app.
    /// </summary>
    public required string AppId { get; init; }
}
