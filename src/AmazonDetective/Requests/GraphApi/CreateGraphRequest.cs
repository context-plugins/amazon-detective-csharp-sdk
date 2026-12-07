using AmazonDetective.Models;

namespace AmazonDetective.Requests.GraphApi;

/// <summary>
/// The inputs of the CreateGraph operation.
/// </summary>
public sealed record CreateGraphRequest
{
    public GraphRequest? Body { get; init; }
}
