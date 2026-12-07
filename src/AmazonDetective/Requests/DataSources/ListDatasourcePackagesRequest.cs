using AmazonDetective.Models;

namespace AmazonDetective.Requests.DataSources;

/// <summary>
/// The inputs of the ListDatasourcePackages operation.
/// </summary>
public sealed record ListDatasourcePackagesRequest
{
    public GraphDatasourcesListRequest? Body { get; init; }
}
