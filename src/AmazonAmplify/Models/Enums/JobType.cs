using System;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Enum;

namespace AmazonAmplify.Models.Enums;

/// <summary>
/// The type for the job. If the value is RELEASE, the job was manually released from its source by using the StartJob API. This value is available only for apps that are connected to a repository. If the value is RETRY, the job was manually retried using the StartJob API. If the value is WEB_HOOK, the job was automatically triggered by webhooks. If the value is MANUAL, the job is for a manually deployed app. Manually deployed apps are not connected to a Git repository.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<JobType>))]
public sealed class JobType : OpenStringEnum<JobType>
{
    private JobType(string value) : base(value)
    {
    }

    public static readonly JobType Release = new("RELEASE");

    public static readonly JobType Retry = new("RETRY");

    public static readonly JobType Manual = new("MANUAL");

    public static readonly JobType WebHook = new("WEB_HOOK");

    public TResult Match<TResult>(Func<TResult> onRelease,
        Func<TResult> onRetry,
        Func<TResult> onManual,
        Func<TResult> onWebHook,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Release => onRelease(),
            _ when this == Retry => onRetry(),
            _ when this == Manual => onManual(),
            _ when this == WebHook => onWebHook(),
            _ => otherwise(Value)
        };

    public void Match(Action onRelease, Action onRetry, Action onManual, Action onWebHook, Action<string> otherwise)
    {
        if (this == Release) onRelease();
        else if (this == Retry) onRetry();
        else if (this == Manual) onManual();
        else if (this == WebHook) onWebHook();
        else otherwise(Value);
    }
}
