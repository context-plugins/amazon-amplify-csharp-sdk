namespace AmazonAmplify.Requests.Operations;

/// <summary>
/// The inputs of the StopJob operation.
/// </summary>
public sealed record StopJobRequest
{
    /// <summary>
    /// The unique ID for an Amplify app.
    /// </summary>
    public required string AppId { get; init; }

    /// <summary>
    /// The name of the branch to use for the stop job request.
    /// </summary>
    public required string BranchName { get; init; }

    /// <summary>
    /// The unique id for the job.
    /// </summary>
    public required string JobId { get; init; }
}
