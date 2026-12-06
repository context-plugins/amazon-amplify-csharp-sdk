using AmazonAmplify.Models;

namespace AmazonAmplify.Requests.Jobs;

/// <summary>
/// The inputs of the StartJob operation.
/// </summary>
public sealed record StartJobRequest
{
    /// <summary>
    /// The unique ID for an Amplify app.
    /// </summary>
    public required string AppId { get; init; }

    /// <summary>
    /// The name of the branch to use for the job.
    /// </summary>
    public required string BranchName { get; init; }

    public AppsBranchesJobsRequest? Body { get; init; }
}
