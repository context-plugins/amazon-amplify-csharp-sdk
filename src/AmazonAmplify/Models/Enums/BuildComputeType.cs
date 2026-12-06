using System;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Enum;

namespace AmazonAmplify.Models.Enums;

/// <summary>
/// Specifies the size of the build instance. Amplify supports three instance sizes: STANDARD_8GB, LARGE_16GB, and XLARGE_72GB. If you don't specify a value, Amplify uses the STANDARD_8GB default. The following list describes the CPU, memory, and storage capacity for each build instance type: STANDARD_8GB vCPUs: 4 Memory: 8 GiB Disk space: 128 GB LARGE_16GB vCPUs: 8 Memory: 16 GiB Disk space: 128 GB XLARGE_72GB vCPUs: 36 Memory: 72 GiB Disk space: 256 GB
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BuildComputeType>))]
public sealed class BuildComputeType : OpenStringEnum<BuildComputeType>
{
    private BuildComputeType(string value) : base(value)
    {
    }

    public static readonly BuildComputeType Standard8Gb = new("STANDARD_8GB");

    public static readonly BuildComputeType Large16Gb = new("LARGE_16GB");

    public static readonly BuildComputeType Xlarge72Gb = new("XLARGE_72GB");

    public TResult Match<TResult>(Func<TResult> onStandard8Gb,
        Func<TResult> onLarge16Gb,
        Func<TResult> onXlarge72Gb,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard8Gb => onStandard8Gb(),
            _ when this == Large16Gb => onLarge16Gb(),
            _ when this == Xlarge72Gb => onXlarge72Gb(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard8Gb, Action onLarge16Gb, Action onXlarge72Gb, Action<string> otherwise)
    {
        if (this == Standard8Gb) onStandard8Gb();
        else if (this == Large16Gb) onLarge16Gb();
        else if (this == Xlarge72Gb) onXlarge72Gb();
        else otherwise(Value);
    }
}
