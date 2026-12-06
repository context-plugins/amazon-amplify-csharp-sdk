namespace AmazonAmplify.Requests.Domains;

/// <summary>
/// The inputs of the GetDomainAssociation operation.
/// </summary>
public sealed record GetDomainAssociationRequest
{
    /// <summary>
    /// The unique id for an Amplify app.
    /// </summary>
    public required string AppId { get; init; }

    /// <summary>
    /// The name of the domain.
    /// </summary>
    public required string DomainName { get; init; }
}
