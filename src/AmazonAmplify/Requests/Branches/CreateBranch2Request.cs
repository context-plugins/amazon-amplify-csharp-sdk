using AmazonAmplify.Models;

namespace AmazonAmplify.Requests.Branches;

/// <summary>
/// The inputs of the CreateBranch2 operation.
/// </summary>
public sealed record CreateBranch2Request
{
    /// <summary>
    /// The unique ID for an Amplify app.
    /// </summary>
    public required string AppId { get; init; }

    public AppsBranchesRequest? Body { get; init; }
}
