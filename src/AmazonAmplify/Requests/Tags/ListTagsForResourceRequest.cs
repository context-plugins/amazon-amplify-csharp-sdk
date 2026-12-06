namespace AmazonAmplify.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) to use to list tags.
    /// </summary>
    public required string ResourceArn { get; init; }
}
