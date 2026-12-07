using AmazonDetective.Models;

namespace AmazonDetective.Requests.Members;

/// <summary>
/// The inputs of the DeleteMembers2 operation.
/// </summary>
public sealed record DeleteMembers2Request
{
    public GraphMembersRemovalRequest? Body { get; init; }
}
