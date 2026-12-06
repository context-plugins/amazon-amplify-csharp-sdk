using AmazonAmplify.Models;

namespace AmazonAmplify.Requests.Apps;

/// <summary>
/// The inputs of the CreateApp operation.
/// </summary>
public sealed record CreateAppRequest
{
    public AppsRequest? Body { get; init; }
}
