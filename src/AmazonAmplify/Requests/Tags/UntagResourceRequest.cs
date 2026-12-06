using System.Collections.Generic;

namespace AmazonAmplify.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) to use to untag a resource.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// The tag keys to use to untag a resource.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
