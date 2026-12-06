namespace AmazonAmplify.Requests.Operations;

/// <summary>
/// The inputs of the GetArtifactUrl operation.
/// </summary>
public sealed record GetArtifactUrlRequest
{
    /// <summary>
    /// The unique ID for an artifact.
    /// </summary>
    public required string ArtifactId { get; init; }
}
