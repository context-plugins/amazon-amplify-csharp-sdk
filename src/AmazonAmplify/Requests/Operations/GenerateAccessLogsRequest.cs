using AmazonAmplify.Models;

namespace AmazonAmplify.Requests.Operations;

/// <summary>
/// The inputs of the GenerateAccessLogs operation.
/// </summary>
public sealed record GenerateAccessLogsRequest
{
    /// <summary>
    /// The unique ID for an Amplify app.
    /// </summary>
    public required string AppId { get; init; }

    public AppsAccesslogsRequest? Body { get; init; }
}
