using AmazonDetective.Core;
using AmazonDetective.Core.Authentication;
using AmazonDetective.Core.Authentication.ApiKey;

namespace AmazonDetective;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonDetectiveClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_DETECTIVE_SIGV4"));
    }
}
