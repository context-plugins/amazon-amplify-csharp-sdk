using AmazonAmplify.Core;
using AmazonAmplify.Core.Authentication;
using AmazonAmplify.Core.Authentication.ApiKey;

namespace AmazonAmplify;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonAmplifyClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_AMPLIFY_SIGV4"));
    }
}
