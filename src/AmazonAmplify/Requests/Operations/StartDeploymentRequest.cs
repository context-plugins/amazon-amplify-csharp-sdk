using AmazonAmplify.Models;

namespace AmazonAmplify.Requests.Operations;

/// <summary>
/// The inputs of the StartDeployment operation.
/// </summary>
public sealed record StartDeploymentRequest
{
    /// <summary>
    /// The unique ID for an Amplify app.
    /// </summary>
    public required string AppId { get; init; }

    /// <summary>
    /// The name of the branch to use for the deployment job.
    /// </summary>
    public required string BranchName { get; init; }

    public AppsBranchesDeploymentsStartRequest? Body { get; init; }
}
