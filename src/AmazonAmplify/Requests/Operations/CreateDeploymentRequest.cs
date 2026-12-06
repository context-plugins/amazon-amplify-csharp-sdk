using AmazonAmplify.Models;

namespace AmazonAmplify.Requests.Operations;

/// <summary>
/// The inputs of the CreateDeployment operation.
/// </summary>
public sealed record CreateDeploymentRequest
{
    /// <summary>
    /// The unique ID for an Amplify app.
    /// </summary>
    public required string AppId { get; init; }

    /// <summary>
    /// The name of the branch to use for the job.
    /// </summary>
    public required string BranchName { get; init; }

    public AppsBranchesDeploymentsRequest? Body { get; init; }
}
