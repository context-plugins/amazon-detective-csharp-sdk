using AmazonDetective.Models;

namespace AmazonDetective.Requests.GraphApi;

/// <summary>
/// The inputs of the ListDatasourcePackages2 operation.
/// </summary>
public sealed record ListDatasourcePackages2Request
{
    public GraphDatasourcesListRequest? Body { get; init; }
}
