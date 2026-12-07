using AmazonDetective.Models;

namespace AmazonDetective.Requests.GraphApi;

/// <summary>
/// The inputs of the DeleteGraph operation.
/// </summary>
public sealed record DeleteGraphRequest
{
    public GraphRemovalRequest? Body { get; init; }
}
