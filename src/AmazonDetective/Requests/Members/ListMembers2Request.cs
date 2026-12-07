using AmazonDetective.Models;

namespace AmazonDetective.Requests.Members;

/// <summary>
/// The inputs of the ListMembers2 operation.
/// </summary>
public sealed record ListMembers2Request
{
    public GraphMembersListRequest? Body { get; init; }
}
