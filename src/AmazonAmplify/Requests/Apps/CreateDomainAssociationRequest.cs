using AmazonAmplify.Models;

namespace AmazonAmplify.Requests.Apps;

/// <summary>
/// The inputs of the CreateDomainAssociation operation.
/// </summary>
public sealed record CreateDomainAssociationRequest
{
    /// <summary>
    /// The unique ID for an Amplify app.
    /// </summary>
    public required string AppId { get; init; }

    public AppsDomainsRequest? Body { get; init; }
}
