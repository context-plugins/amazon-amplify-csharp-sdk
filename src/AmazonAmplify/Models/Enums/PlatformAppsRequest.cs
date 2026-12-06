using System;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Enum;

namespace AmazonAmplify.Models.Enums;

/// <summary>
/// The platform for the Amplify app. For a static app, set the platform type to WEB. For a dynamic server-side rendered (SSR) app, set the platform type to WEB_COMPUTE. For an app requiring Amplify Hosting's original SSR support only, set the platform type to WEB_DYNAMIC. If you are deploying an SSG only app with Next.js version 14 or later, you must set the platform type to WEB_COMPUTE and set the artifacts baseDirectory to .next in the application's build settings. For an example of the build specification settings, see Amplify build settings for a Next.js 14 SSG application in the Amplify Host
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PlatformAppsRequest>))]
public sealed class PlatformAppsRequest : OpenStringEnum<PlatformAppsRequest>
{
    private PlatformAppsRequest(string value) : base(value)
    {
    }

    public static readonly PlatformAppsRequest Web = new("WEB");

    public static readonly PlatformAppsRequest WebDynamic = new("WEB_DYNAMIC");

    public static readonly PlatformAppsRequest WebCompute = new("WEB_COMPUTE");

    public TResult Match<TResult>(Func<TResult> onWeb,
        Func<TResult> onWebDynamic,
        Func<TResult> onWebCompute,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Web => onWeb(),
            _ when this == WebDynamic => onWebDynamic(),
            _ when this == WebCompute => onWebCompute(),
            _ => otherwise(Value)
        };

    public void Match(Action onWeb, Action onWebDynamic, Action onWebCompute, Action<string> otherwise)
    {
        if (this == Web) onWeb();
        else if (this == WebDynamic) onWebDynamic();
        else if (this == WebCompute) onWebCompute();
        else otherwise(Value);
    }
}
