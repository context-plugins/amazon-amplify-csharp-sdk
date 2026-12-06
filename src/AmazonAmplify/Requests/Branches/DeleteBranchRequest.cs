namespace AmazonAmplify.Requests.Branches;

/// <summary>
/// The inputs of the DeleteBranch operation.
/// </summary>
public sealed record DeleteBranchRequest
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
