using AmazonAmplify.Models;

namespace AmazonAmplify.Requests.Domains;

/// <summary>
/// The inputs of the CreateDomainAssociation2 operation.
/// </summary>
public sealed record CreateDomainAssociation2Request
{
    /// <summary>
    /// The unique ID for an Amplify app.
    /// </summary>
    public required string AppId { get; init; }

    public AppsDomainsRequest? Body { get; init; }
}
