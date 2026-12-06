using System;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Enum;

namespace AmazonAmplify.Models.Enums;

/// <summary>
/// Describes the current stage for the autocreated branch.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Stage>))]
public sealed class Stage : OpenStringEnum<Stage>
{
    private Stage(string value) : base(value)
    {
    }

    public static readonly Stage Production = new("PRODUCTION");

    public static readonly Stage Beta = new("BETA");

    public static readonly Stage Development = new("DEVELOPMENT");

    public static readonly Stage Experimental = new("EXPERIMENTAL");

    public static readonly Stage PullRequest = new("PULL_REQUEST");

    public TResult Match<TResult>(Func<TResult> onProduction,
        Func<TResult> onBeta,
        Func<TResult> onDevelopment,
        Func<TResult> onExperimental,
        Func<TResult> onPullRequest,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Production => onProduction(),
            _ when this == Beta => onBeta(),
            _ when this == Development => onDevelopment(),
            _ when this == Experimental => onExperimental(),
            _ when this == PullRequest => onPullRequest(),
            _ => otherwise(Value)
        };

    public void Match(Action onProduction,
        Action onBeta,
        Action onDevelopment,
        Action onExperimental,
        Action onPullRequest,
        Action<string> otherwise)
    {
        if (this == Production) onProduction();
        else if (this == Beta) onBeta();
        else if (this == Development) onDevelopment();
        else if (this == Experimental) onExperimental();
        else if (this == PullRequest) onPullRequest();
        else otherwise(Value);
    }
}
