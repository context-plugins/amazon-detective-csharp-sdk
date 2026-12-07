using AmazonDetective.Models;

namespace AmazonDetective.Requests.GraphApi;

/// <summary>
/// The inputs of the BatchGetGraphMemberDatasources2 operation.
/// </summary>
public sealed record BatchGetGraphMemberDatasources2Request
{
    public GraphDatasourcesGetRequest? Body { get; init; }
}
