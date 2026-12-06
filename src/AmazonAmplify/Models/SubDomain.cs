using System;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Models;

namespace AmazonAmplify.Models;

public record SubDomain
{
    [JsonPropertyName("subDomainSetting")]
    public required SubDomainSetting SubDomainSetting
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The verified status of the subdomain
    /// </summary>
    [JsonPropertyName("verified")]
    public required bool Verified { get; init; }

    /// <summary>
    /// The DNS record for the subdomain.
    /// </summary>
    [JsonPropertyName("dnsRecord")]
    public required string DnsRecord
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
