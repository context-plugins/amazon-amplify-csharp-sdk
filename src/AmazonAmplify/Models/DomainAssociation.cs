using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Extensions;
using AmazonAmplify.Core.Models;
using AmazonAmplify.Models.Enums;

namespace AmazonAmplify.Models;

public record DomainAssociation
{
    /// <summary>
    /// The Amazon Resource Name (ARN) for the domain association.
    /// </summary>
    [JsonPropertyName("domainAssociationArn")]
    public required string DomainAssociationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the domain.
    /// </summary>
    [JsonPropertyName("domainName")]
    public required string DomainName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Enables the automated creation of subdomains for branches.
    /// </summary>
    [JsonPropertyName("enableAutoSubDomain")]
    public required bool EnableAutoSubDomain { get; init; }

    /// <summary>
    /// Sets branch patterns for automatic subdomain creation.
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

    /// <summary>
    /// The current status of the domain association.
    /// </summary>
    [JsonPropertyName("domainStatus")]
    public required DomainStatus DomainStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the domain update operation that is currently in progress. The following list describes the valid update states. REQUESTING_CERTIFICATE The certificate is in the process of being updated. PENDING_VERIFICATION Indicates that an Amplify managed certificate is in the process of being verified. This occurs during the creation of a custom domain or when a custom domain is updated to use a managed certificate. IMPORTING_CUSTOM_CERTIFICATE Indicates that an Amplify custom certificate is in the process of being imported. This occurs during the creation of a custom domain or when a custom
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updateStatus")]
    public UpdateStatus? UpdateStatus { get; init; }

    /// <summary>
    /// Additional information that describes why the domain association is in the current state.
    /// </summary>
    [JsonPropertyName("statusReason")]
    public required string StatusReason
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The DNS record for certificate verification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificateVerificationDNSRecord")]
    public string? CertificateVerificationDnsRecord { get; init; }

    /// <summary>
    /// The subdomains for the domain association.
    /// </summary>
    [JsonPropertyName("subDomains")]
    public required IReadOnlyList<SubDomain> SubDomains
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificate")]
    public Certificate? Certificate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DomainAssociation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DomainAssociationArn.ValueEquals(other.DomainAssociationArn)
            && DomainName.ValueEquals(other.DomainName)
            && EnableAutoSubDomain.ValueEquals(other.EnableAutoSubDomain)
            && AutoSubDomainCreationPatterns.ValueEquals(other.AutoSubDomainCreationPatterns)
            && AutoSubDomainIamRole.ValueEquals(other.AutoSubDomainIamRole)
            && DomainStatus.ValueEquals(other.DomainStatus)
            && UpdateStatus.ValueEquals(other.UpdateStatus)
            && StatusReason.ValueEquals(other.StatusReason)
            && CertificateVerificationDnsRecord.ValueEquals(other.CertificateVerificationDnsRecord)
            && SubDomains.ValueEquals(other.SubDomains)
            && Certificate.ValueEquals(other.Certificate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DomainAssociationArn);
        hash.AddValue(DomainName);
        hash.AddValue(EnableAutoSubDomain);
        hash.AddValue(AutoSubDomainCreationPatterns);
        hash.AddValue(AutoSubDomainIamRole);
        hash.AddValue(DomainStatus);
        hash.AddValue(UpdateStatus);
        hash.AddValue(StatusReason);
        hash.AddValue(CertificateVerificationDnsRecord);
        hash.AddValue(SubDomains);
        hash.AddValue(Certificate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
