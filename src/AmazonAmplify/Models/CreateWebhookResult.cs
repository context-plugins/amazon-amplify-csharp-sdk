using System;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Models;

namespace AmazonAmplify.Models;

public record CreateWebhookResult
{
    [JsonPropertyName("webhook")]
    public required Webhook Webhook
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
