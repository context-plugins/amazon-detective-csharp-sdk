using AmazonDetective.Models;

namespace AmazonDetective.Requests.Invitations;

/// <summary>
/// The inputs of the ListInvitations operation.
/// </summary>
public sealed record ListInvitationsRequest
{
    public InvitationsListRequest? Body { get; init; }
}
