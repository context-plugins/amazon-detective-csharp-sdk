using System.Net.Http;

namespace AmazonDetective.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
