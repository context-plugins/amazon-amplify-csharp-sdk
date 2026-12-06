using System;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Enum;

namespace AmazonAmplify.Models.Enums;

/// <summary>
/// The status of the domain update operation that is currently in progress. The following list describes the valid update states. REQUESTING_CERTIFICATE The certificate is in the process of being updated. PENDING_VERIFICATION Indicates that an Amplify managed certificate is in the process of being verified. This occurs during the creation of a custom domain or when a custom domain is updated to use a managed certificate. IMPORTING_CUSTOM_CERTIFICATE Indicates that an Amplify custom certificate is in the process of being imported. This occurs during the creation of a custom domain or when a custom
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UpdateStatus>))]
public sealed class UpdateStatus : OpenStringEnum<UpdateStatus>
{
    private UpdateStatus(string value) : base(value)
    {
    }

    public static readonly UpdateStatus RequestingCertificate = new("REQUESTING_CERTIFICATE");

    public static readonly UpdateStatus PendingVerification = new("PENDING_VERIFICATION");

    public static readonly UpdateStatus ImportingCustomCertificate = new("IMPORTING_CUSTOM_CERTIFICATE");

    public static readonly UpdateStatus PendingDeployment = new("PENDING_DEPLOYMENT");

    public static readonly UpdateStatus AwaitingAppCname = new("AWAITING_APP_CNAME");

    public static readonly UpdateStatus UpdateComplete = new("UPDATE_COMPLETE");

    public static readonly UpdateStatus UpdateFailed = new("UPDATE_FAILED");

    public TResult Match<TResult>(Func<TResult> onRequestingCertificate,
        Func<TResult> onPendingVerification,
        Func<TResult> onImportingCustomCertificate,
        Func<TResult> onPendingDeployment,
        Func<TResult> onAwaitingAppCname,
        Func<TResult> onUpdateComplete,
        Func<TResult> onUpdateFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RequestingCertificate => onRequestingCertificate(),
            _ when this == PendingVerification => onPendingVerification(),
            _ when this == ImportingCustomCertificate => onImportingCustomCertificate(),
            _ when this == PendingDeployment => onPendingDeployment(),
            _ when this == AwaitingAppCname => onAwaitingAppCname(),
            _ when this == UpdateComplete => onUpdateComplete(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onRequestingCertificate,
        Action onPendingVerification,
        Action onImportingCustomCertificate,
        Action onPendingDeployment,
        Action onAwaitingAppCname,
        Action onUpdateComplete,
        Action onUpdateFailed,
        Action<string> otherwise)
    {
        if (this == RequestingCertificate) onRequestingCertificate();
        else if (this == PendingVerification) onPendingVerification();
        else if (this == ImportingCustomCertificate) onImportingCustomCertificate();
        else if (this == PendingDeployment) onPendingDeployment();
        else if (this == AwaitingAppCname) onAwaitingAppCname();
        else if (this == UpdateComplete) onUpdateComplete();
        else if (this == UpdateFailed) onUpdateFailed();
        else otherwise(Value);
    }
}
