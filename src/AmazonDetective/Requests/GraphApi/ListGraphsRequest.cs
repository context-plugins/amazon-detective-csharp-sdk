using AmazonDetective.Models;

namespace AmazonDetective.Requests.GraphApi;

/// <summary>
/// The inputs of the ListGraphs operation.
/// </summary>
public sealed record ListGraphsRequest
{
    public GraphsListRequest? Body { get; init; }
}
