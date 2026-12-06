using AmazonAmplify.Models;

namespace AmazonAmplify.Requests.Apps;

/// <summary>
/// The inputs of the CreateBranch operation.
/// </summary>
public sealed record CreateBranchRequest
{
    /// <summary>
    /// The unique ID for an Amplify app.
    /// </summary>
    public required string AppId { get; init; }

    public AppsBranchesRequest? Body { get; init; }
}
