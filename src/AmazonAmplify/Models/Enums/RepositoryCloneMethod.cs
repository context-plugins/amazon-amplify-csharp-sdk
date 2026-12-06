using System;
using System.Text.Json.Serialization;
using AmazonAmplify.Core.Enum;

namespace AmazonAmplify.Models.Enums;

/// <summary>
/// This is for internal use. The Amplify service uses this parameter to specify the authentication protocol to use to access the Git repository for an Amplify app. Amplify specifies TOKEN for a GitHub repository, SIGV4 for an Amazon Web Services CodeCommit repository, and SSH for GitLab and Bitbucket repositories.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RepositoryCloneMethod>))]
public sealed class RepositoryCloneMethod : OpenStringEnum<RepositoryCloneMethod>
{
    private RepositoryCloneMethod(string value) : base(value)
    {
    }

    public static readonly RepositoryCloneMethod Ssh = new("SSH");

    public static readonly RepositoryCloneMethod Token = new("TOKEN");

    public static readonly RepositoryCloneMethod Sigv4 = new("SIGV4");

    public TResult Match<TResult>(Func<TResult> onSsh,
        Func<TResult> onToken,
        Func<TResult> onSigv4,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ssh => onSsh(),
            _ when this == Token => onToken(),
            _ when this == Sigv4 => onSigv4(),
            _ => otherwise(Value)
        };

    public void Match(Action onSsh, Action onToken, Action onSigv4, Action<string> otherwise)
    {
        if (this == Ssh) onSsh();
        else if (this == Token) onToken();
        else if (this == Sigv4) onSigv4();
        else otherwise(Value);
    }
}
