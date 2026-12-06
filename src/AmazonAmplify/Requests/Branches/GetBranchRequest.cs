namespace AmazonAmplify.Requests.Branches;

/// <summary>
/// The inputs of the GetBranch operation.
/// </summary>
public sealed record GetBranchRequest
{
    /// <summary>
    /// The unique ID for an Amplify app.
    /// </summary>
    public required string AppId { get; init; }

    /// <summary>
    /// The name of the branch.
    /// </summary>
    public required string BranchName { get; init; }
}
