using System;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Enum;

namespace AmazonAmplify.Models.Enums;

/// <summary>
/// The status of the process to associate or disassociate a web ACL to an Amplify app.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<WafStatus>))]
public sealed class WafStatus : OpenStringEnum<WafStatus>
{
    private WafStatus(string value) : base(value)
    {
    }

    public static readonly WafStatus Associating = new("ASSOCIATING");

    public static readonly WafStatus AssociationFailed = new("ASSOCIATION_FAILED");

    public static readonly WafStatus AssociationSuccess = new("ASSOCIATION_SUCCESS");

    public static readonly WafStatus Disassociating = new("DISASSOCIATING");

    public static readonly WafStatus DisassociationFailed = new("DISASSOCIATION_FAILED");

    public TResult Match<TResult>(Func<TResult> onAssociating,
        Func<TResult> onAssociationFailed,
        Func<TResult> onAssociationSuccess,
        Func<TResult> onDisassociating,
        Func<TResult> onDisassociationFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Associating => onAssociating(),
            _ when this == AssociationFailed => onAssociationFailed(),
            _ when this == AssociationSuccess => onAssociationSuccess(),
            _ when this == Disassociating => onDisassociating(),
            _ when this == DisassociationFailed => onDisassociationFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onAssociating,
        Action onAssociationFailed,
        Action onAssociationSuccess,
        Action onDisassociating,
        Action onDisassociationFailed,
        Action<string> otherwise)
    {
        if (this == Associating) onAssociating();
        else if (this == AssociationFailed) onAssociationFailed();
        else if (this == AssociationSuccess) onAssociationSuccess();
        else if (this == Disassociating) onDisassociating();
        else if (this == DisassociationFailed) onDisassociationFailed();
        else otherwise(Value);
    }
}
