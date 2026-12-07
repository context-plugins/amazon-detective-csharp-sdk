using AmazonDetective.Models;

namespace AmazonDetective.Requests.Invitations;

/// <summary>
/// The inputs of the AcceptInvitation operation.
/// </summary>
public sealed record AcceptInvitationRequest
{
    public InvitationRequest? Body { get; init; }
}
