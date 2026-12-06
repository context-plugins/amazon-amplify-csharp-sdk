using System;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Enum;

namespace AmazonAmplify.Models.Enums;

/// <summary>
/// The current status for the job.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Created = new("CREATED");

    public static readonly Status Pending = new("PENDING");

    public static readonly Status Provisioning = new("PROVISIONING");

    public static readonly Status Running = new("RUNNING");

    public static readonly Status Failed = new("FAILED");

    public static readonly Status Succeed = new("SUCCEED");

    public static readonly Status Cancelling = new("CANCELLING");

    public static readonly Status Cancelled = new("CANCELLED");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onPending,
        Func<TResult> onProvisioning,
        Func<TResult> onRunning,
        Func<TResult> onFailed,
        Func<TResult> onSucceed,
        Func<TResult> onCancelling,
        Func<TResult> onCancelled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == Pending => onPending(),
            _ when this == Provisioning => onProvisioning(),
            _ when this == Running => onRunning(),
            _ when this == Failed => onFailed(),
            _ when this == Succeed => onSucceed(),
            _ when this == Cancelling => onCancelling(),
            _ when this == Cancelled => onCancelled(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated,
        Action onPending,
        Action onProvisioning,
        Action onRunning,
        Action onFailed,
        Action onSucceed,
        Action onCancelling,
        Action onCancelled,
        Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == Pending) onPending();
        else if (this == Provisioning) onProvisioning();
        else if (this == Running) onRunning();
        else if (this == Failed) onFailed();
        else if (this == Succeed) onSucceed();
        else if (this == Cancelling) onCancelling();
        else if (this == Cancelled) onCancelled();
        else otherwise(Value);
    }
}
