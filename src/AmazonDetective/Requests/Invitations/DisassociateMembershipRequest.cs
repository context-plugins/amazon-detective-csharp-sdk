using AmazonDetective.Models;

namespace AmazonDetective.Requests.Invitations;

/// <summary>
/// The inputs of the DisassociateMembership operation.
/// </summary>
public sealed record DisassociateMembershipRequest
{
    public MembershipRemovalRequest? Body { get; init; }
}
