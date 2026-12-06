namespace AmazonAmplify.Requests.WebhooksApi;

/// <summary>
/// The inputs of the GetWebhook operation.
/// </summary>
public sealed record GetWebhookRequest
{
    /// <summary>
    /// The unique ID for a webhook.
    /// </summary>
    public required string WebhookId { get; init; }
}
