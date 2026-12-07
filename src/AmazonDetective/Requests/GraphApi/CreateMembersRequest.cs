using AmazonDetective.Models;

namespace AmazonDetective.Requests.GraphApi;

/// <summary>
/// The inputs of the CreateMembers operation.
/// </summary>
public sealed record CreateMembersRequest
{
    public GraphMembersRequest? Body { get; init; }
}
