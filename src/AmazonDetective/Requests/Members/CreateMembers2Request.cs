using AmazonDetective.Models;

namespace AmazonDetective.Requests.Members;

/// <summary>
/// The inputs of the CreateMembers2 operation.
/// </summary>
public sealed record CreateMembers2Request
{
    public GraphMembersRequest? Body { get; init; }
}
