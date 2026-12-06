using AmazonAmplify.Models;

namespace AmazonAmplify.Requests.Domains;

/// <summary>
/// The inputs of the UpdateDomainAssociation operation.
/// </summary>
public sealed record UpdateDomainAssociationRequest
{
    /// <summary>
    /// The unique ID for an Amplify app.
    /// </summary>
    public required string AppId { get; init; }

    /// <summary>
    /// The name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    public AppsDomainsRequestUpdateDomainAssociation? Body { get; init; }
}
