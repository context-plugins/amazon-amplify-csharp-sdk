using AmazonAmplify.Models;

namespace AmazonAmplify.Requests.WebhooksApi;

/// <summary>
/// The inputs of the CreateWebhook operation.
/// </summary>
public sealed record CreateWebhookRequest
{
    /// <summary>
    /// The unique ID for an Amplify app.
    /// </summary>
    public required string AppId { get; init; }

    public AppsWebhooksRequest? Body { get; init; }
}
