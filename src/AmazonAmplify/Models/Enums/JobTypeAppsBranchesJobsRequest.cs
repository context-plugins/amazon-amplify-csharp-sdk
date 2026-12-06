using System;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Enum;

namespace AmazonAmplify.Models.Enums;

/// <summary>
/// Describes the type for the job. The job type RELEASE starts a new job with the latest change from the specified branch. This value is available only for apps that are connected to a repository. The job type RETRY retries an existing job. If the job type value is RETRY, the jobId is also required.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<JobTypeAppsBranchesJobsRequest>))]
public sealed class JobTypeAppsBranchesJobsRequest : OpenStringEnum<JobTypeAppsBranchesJobsRequest>
{
    private JobTypeAppsBranchesJobsRequest(string value) : base(value)
    {
    }

    public static readonly JobTypeAppsBranchesJobsRequest Release = new("RELEASE");

    public static readonly JobTypeAppsBranchesJobsRequest Retry = new("RETRY");

    public static readonly JobTypeAppsBranchesJobsRequest Manual = new("MANUAL");

    public static readonly JobTypeAppsBranchesJobsRequest WebHook = new("WEB_HOOK");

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
