namespace AmazonAmplify.Requests.Jobs;

/// <summary>
/// The inputs of the DeleteJob operation.
/// </summary>
public sealed record DeleteJobRequest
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
