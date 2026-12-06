using System;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Enum;

namespace AmazonAmplify.Models.Enums;

/// <summary>
/// The type of source specified by the sourceURL. If the value is ZIP, the source is a .zip file. If the value is BUCKET_PREFIX, the source is an Amazon S3 bucket and prefix. If no value is specified, the default is ZIP.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceUrlType>))]
public sealed class SourceUrlType : OpenStringEnum<SourceUrlType>
{
    private SourceUrlType(string value) : base(value)
    {
    }

    public static readonly SourceUrlType Zip = new("ZIP");

    public static readonly SourceUrlType BucketPrefix = new("BUCKET_PREFIX");

    public TResult Match<TResult>(Func<TResult> onZip, Func<TResult> onBucketPrefix, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Zip => onZip(),
            _ when this == BucketPrefix => onBucketPrefix(),
            _ => otherwise(Value)
        };

    public void Match(Action onZip, Action onBucketPrefix, Action<string> otherwise)
    {
        if (this == Zip) onZip();
        else if (this == BucketPrefix) onBucketPrefix();
        else otherwise(Value);
    }
}
