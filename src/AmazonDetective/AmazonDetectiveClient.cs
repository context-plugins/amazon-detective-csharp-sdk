using System.Net.Http;
using AmazonDetective.Api;
using AmazonDetective.Core;
using AmazonDetective.Core.Configuration;
using AmazonDetective.Core.Logging;
using AmazonDetective.Core.Models;

namespace AmazonDetective;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon Detective. 4 operation(s).
/// </summary>
public sealed class AmazonDetectiveClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonDetectiveClient(HttpClient httpClient, AmazonDetectiveClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonDetectiveClient/2018-10-26 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2018-10-26"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_DETECTIVE_LOG"),
            "AmazonDetectiveClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public DataSources DataSources => field ??= new DataSources(_rawClient, _server, _auth);

    public GraphApi GraphApi => field ??= new GraphApi(_rawClient, _server, _auth);

    public Investigations Investigations => field ??= new Investigations(_rawClient, _server, _auth);

    public Invitations Invitations => field ??= new Invitations(_rawClient, _server, _auth);

    public Members Members => field ??= new Members(_rawClient, _server, _auth);

    public Organizations Organizations => field ??= new Organizations(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);
}
