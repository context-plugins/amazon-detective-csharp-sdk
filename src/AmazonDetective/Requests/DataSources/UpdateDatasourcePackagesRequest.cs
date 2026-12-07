using AmazonDetective.Models;

namespace AmazonDetective.Requests.DataSources;

/// <summary>
/// The inputs of the UpdateDatasourcePackages operation.
/// </summary>
public sealed record UpdateDatasourcePackagesRequest
{
    public GraphDatasourcesUpdateRequest? Body { get; init; }
}
