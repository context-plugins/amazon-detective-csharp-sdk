using AmazonDetective.Models;

namespace AmazonDetective.Requests.GraphApi;

/// <summary>
/// The inputs of the UpdateDatasourcePackages2 operation.
/// </summary>
public sealed record UpdateDatasourcePackages2Request
{
    public GraphDatasourcesUpdateRequest? Body { get; init; }
}
