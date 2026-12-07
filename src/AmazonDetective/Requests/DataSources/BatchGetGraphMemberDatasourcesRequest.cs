using AmazonDetective.Models;

namespace AmazonDetective.Requests.DataSources;

/// <summary>
/// The inputs of the BatchGetGraphMemberDatasources operation.
/// </summary>
public sealed record BatchGetGraphMemberDatasourcesRequest
{
    public GraphDatasourcesGetRequest? Body { get; init; }
}
