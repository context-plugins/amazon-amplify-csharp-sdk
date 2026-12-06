using System;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Enum;

namespace AmazonAmplify.Models.Enums;

/// <summary>
/// The current status of the domain association.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DomainStatus>))]
public sealed class DomainStatus : OpenStringEnum<DomainStatus>
{
    private DomainStatus(string value) : base(value)
    {
    }

    public static readonly DomainStatus PendingVerification = new("PENDING_VERIFICATION");

    public static readonly DomainStatus InProgress = new("IN_PROGRESS");

    public static readonly DomainStatus Available = new("AVAILABLE");

    public static readonly DomainStatus ImportingCustomCertificate = new("IMPORTING_CUSTOM_CERTIFICATE");

    public static readonly DomainStatus PendingDeployment = new("PENDING_DEPLOYMENT");

    public static readonly DomainStatus AwaitingAppCname = new("AWAITING_APP_CNAME");

    public static readonly DomainStatus Failed = new("FAILED");

    public static readonly DomainStatus Creating = new("CREATING");

    public static readonly DomainStatus RequestingCertificate = new("REQUESTING_CERTIFICATE");

    public static readonly DomainStatus Updating = new("UPDATING");

    public TResult Match<TResult>(Func<TResult> onPendingVerification,
        Func<TResult> onInProgress,
        Func<TResult> onAvailable,
        Func<TResult> onImportingCustomCertificate,
        Func<TResult> onPendingDeployment,
        Func<TResult> onAwaitingAppCname,
        Func<TResult> onFailed,
        Func<TResult> onCreating,
        Func<TResult> onRequestingCertificate,
        Func<TResult> onUpdating,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PendingVerification => onPendingVerification(),
            _ when this == InProgress => onInProgress(),
            _ when this == Available => onAvailable(),
            _ when this == ImportingCustomCertificate => onImportingCustomCertificate(),
            _ when this == PendingDeployment => onPendingDeployment(),
            _ when this == AwaitingAppCname => onAwaitingAppCname(),
            _ when this == Failed => onFailed(),
            _ when this == Creating => onCreating(),
            _ when this == RequestingCertificate => onRequestingCertificate(),
            _ when this == Updating => onUpdating(),
            _ => otherwise(Value)
        };

    public void Match(Action onPendingVerification,
        Action onInProgress,
        Action onAvailable,
        Action onImportingCustomCertificate,
        Action onPendingDeployment,
        Action onAwaitingAppCname,
        Action onFailed,
        Action onCreating,
        Action onRequestingCertificate,
        Action onUpdating,
        Action<string> otherwise)
    {
        if (this == PendingVerification) onPendingVerification();
        else if (this == InProgress) onInProgress();
        else if (this == Available) onAvailable();
        else if (this == ImportingCustomCertificate) onImportingCustomCertificate();
        else if (this == PendingDeployment) onPendingDeployment();
        else if (this == AwaitingAppCname) onAwaitingAppCname();
        else if (this == Failed) onFailed();
        else if (this == Creating) onCreating();
        else if (this == RequestingCertificate) onRequestingCertificate();
        else if (this == Updating) onUpdating();
        else otherwise(Value);
    }
}
