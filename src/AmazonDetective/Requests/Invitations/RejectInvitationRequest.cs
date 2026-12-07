using AmazonDetective.Models;

namespace AmazonDetective.Requests.Invitations;

/// <summary>
/// The inputs of the RejectInvitation operation.
/// </summary>
public sealed record RejectInvitationRequest
{
    public InvitationRemovalRequest? Body { get; init; }
}
