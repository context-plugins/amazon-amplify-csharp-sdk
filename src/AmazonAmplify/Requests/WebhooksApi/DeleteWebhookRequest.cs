namespace AmazonAmplify.Requests.WebhooksApi;

/// <summary>
/// The inputs of the DeleteWebhook operation.
/// </summary>
public sealed record DeleteWebhookRequest
{
    /// <summary>
    /// The unique ID for a webhook.
    /// </summary>
    public required string WebhookId { get; init; }
}
