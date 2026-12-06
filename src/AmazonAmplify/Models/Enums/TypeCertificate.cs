using System;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Enum;

namespace AmazonAmplify.Models.Enums;

/// <summary>
/// The type of SSL/TLS certificate that you want to use. Specify AMPLIFY_MANAGED to use the default certificate that Amplify provisions for you. Specify CUSTOM to use your own certificate that you have already added to Certificate Manager in your Amazon Web Services account. Make sure you request (or import) the certificate in the US East (N. Virginia) Region (us-east-1). For more information about using ACM, see Importing certificates into Certificate Manager in the ACM User guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeCertificate>))]
public sealed class TypeCertificate : OpenStringEnum<TypeCertificate>
{
    private TypeCertificate(string value) : base(value)
    {
    }

    public static readonly TypeCertificate AmplifyManaged = new("AMPLIFY_MANAGED");

    public static readonly TypeCertificate Custom = new("CUSTOM");

    public TResult Match<TResult>(Func<TResult> onAmplifyManaged,
        Func<TResult> onCustom,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmplifyManaged => onAmplifyManaged(),
            _ when this == Custom => onCustom(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmplifyManaged, Action onCustom, Action<string> otherwise)
    {
        if (this == AmplifyManaged) onAmplifyManaged();
        else if (this == Custom) onCustom();
        else otherwise(Value);
    }
}
