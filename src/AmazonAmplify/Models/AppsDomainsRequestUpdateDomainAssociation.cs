using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Extensions;
using AmazonAmplify.Core.Models;

namespace AmazonAmplify.Models;

public record AppsDomainsRequestUpdateDomainAssociation
{
    /// <summary>
    /// Enables the automated creation of subdomains for branches.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableAutoSubDomain")]
    public bool? EnableAutoSubDomain { get; init; }

    /// <summary>
    /// Describes the settings for the subdomain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subDomainSettings")]
    public IReadOnlyList<SubDomainSetting>? SubDomainSettings { get; init; }

    /// <summary>
    /// Sets the branch patterns for automatic subdomain creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoSubDomainCreationPatterns")]
    public IReadOnlyList<string>? AutoSubDomainCreationPatterns { get; init; }

    /// <summary>
    /// The required AWS Identity and Access Management (IAM) service role for the Amazon Resource Name (ARN) for automatically creating subdomains.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoSubDomainIAMRole")]
    public string? AutoSubDomainIamRole { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificateSettings")]
    public CertificateSettings? CertificateSettings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AppsDomainsRequestUpdateDomainAssociation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EnableAutoSubDomain.ValueEquals(other.EnableAutoSubDomain)
            && SubDomainSettings.ValueEquals(other.SubDomainSettings)
            && AutoSubDomainCreationPatterns.ValueEquals(other.AutoSubDomainCreationPatterns)
            && AutoSubDomainIamRole.ValueEquals(other.AutoSubDomainIamRole)
            && CertificateSettings.ValueEquals(other.CertificateSettings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EnableAutoSubDomain);
        hash.AddValue(SubDomainSettings);
        hash.AddValue(AutoSubDomainCreationPatterns);
        hash.AddValue(AutoSubDomainIamRole);
        hash.AddValue(CertificateSettings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
