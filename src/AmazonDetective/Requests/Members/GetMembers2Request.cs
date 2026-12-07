using AmazonDetective.Models;

namespace AmazonDetective.Requests.Members;

/// <summary>
/// The inputs of the GetMembers2 operation.
/// </summary>
public sealed record GetMembers2Request
{
    public GraphMembersGetRequest? Body { get; init; }
}
