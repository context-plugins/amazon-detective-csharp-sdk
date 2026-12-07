using AmazonDetective.Models;

namespace AmazonDetective.Requests.GraphApi;

/// <summary>
/// The inputs of the GetMembers operation.
/// </summary>
public sealed record GetMembersRequest
{
    public GraphMembersGetRequest? Body { get; init; }
}
