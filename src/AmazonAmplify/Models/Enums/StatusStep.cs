using System;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Enum;

namespace AmazonAmplify.Models.Enums;

/// <summary>
/// The status of the execution step.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusStep>))]
public sealed class StatusStep : OpenStringEnum<StatusStep>
{
    private StatusStep(string value) : base(value)
    {
    }

    public static readonly StatusStep Created = new("CREATED");

    public static readonly StatusStep Pending = new("PENDING");

    public static readonly StatusStep Provisioning = new("PROVISIONING");

    public static readonly StatusStep Running = new("RUNNING");

    public static readonly StatusStep Failed = new("FAILED");

    public static readonly StatusStep Succeed = new("SUCCEED");

    public static readonly StatusStep Cancelling = new("CANCELLING");

    public static readonly StatusStep Cancelled = new("CANCELLED");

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
