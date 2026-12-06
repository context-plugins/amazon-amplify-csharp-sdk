using System;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Enum;

namespace AmazonAmplify.Models.Enums;

/// <summary>
/// The type of cache configuration to use for an Amplify app. The AMPLIFY_MANAGED cache configuration automatically applies an optimized cache configuration for your app based on its platform, routing rules, and rewrite rules. The AMPLIFY_MANAGED_NO_COOKIES cache configuration type is the same as AMPLIFY_MANAGED, except that it excludes all cookies from the cache key. This is the default setting.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum AmplifyManaged = new("AMPLIFY_MANAGED");

    public static readonly TypeEnum AmplifyManagedNoCookies = new("AMPLIFY_MANAGED_NO_COOKIES");

    public TResult Match<TResult>(Func<TResult> onAmplifyManaged,
        Func<TResult> onAmplifyManagedNoCookies,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmplifyManaged => onAmplifyManaged(),
            _ when this == AmplifyManagedNoCookies => onAmplifyManagedNoCookies(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmplifyManaged, Action onAmplifyManagedNoCookies, Action<string> otherwise)
    {
        if (this == AmplifyManaged) onAmplifyManaged();
        else if (this == AmplifyManagedNoCookies) onAmplifyManagedNoCookies();
        else otherwise(Value);
    }
}
