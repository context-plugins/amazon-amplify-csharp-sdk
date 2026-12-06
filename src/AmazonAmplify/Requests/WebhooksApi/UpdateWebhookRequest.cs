using AmazonAmplify.Models;

namespace AmazonAmplify.Requests.WebhooksApi;

/// <summary>
/// The inputs of the UpdateWebhook operation.
/// </summary>
public sealed record UpdateWebhookRequest
{
    /// <summary>
    /// The unique ID for a webhook.
    /// </summary>
    public required string WebhookId { get; init; }

    public WebhooksRequest? Body { get; init; }
}
