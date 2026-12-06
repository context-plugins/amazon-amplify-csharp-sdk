namespace AmazonAmplify.Requests.Jobs;

/// <summary>
/// The inputs of the GetJob operation.
/// </summary>
public sealed record GetJobRequest
{
    /// <summary>
    /// The unique ID for an Amplify app.
    /// </summary>
    public required string AppId { get; init; }

    /// <summary>
    /// The name of the branch to use for the job.
    /// </summary>
    public required string BranchName { get; init; }

    /// <summary>
    /// The unique ID for the job.
    /// </summary>
    public required string JobId { get; init; }
}
