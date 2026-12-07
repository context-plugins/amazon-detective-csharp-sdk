using AmazonDetective.Models;

namespace AmazonDetective.Requests.GraphApi;

/// <summary>
/// The inputs of the DeleteMembers operation.
/// </summary>
public sealed record DeleteMembersRequest
{
    public GraphMembersRemovalRequest? Body { get; init; }
}
