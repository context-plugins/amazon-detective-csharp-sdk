using System;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Enum;

namespace AmazonDetective.Models.Enums;

/// <summary>
/// The type of behavior graph membership. For an organization account in the organization behavior graph, the type is ORGANIZATION. For an account that was invited to a behavior graph, the type is INVITATION.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InvitationType>))]
public sealed class InvitationType : OpenStringEnum<InvitationType>
{
    private InvitationType(string value) : base(value)
    {
    }

    public static readonly InvitationType Invitation = new("INVITATION");

    public static readonly InvitationType Organization = new("ORGANIZATION");

    public TResult Match<TResult>(Func<TResult> onInvitation,
        Func<TResult> onOrganization,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Invitation => onInvitation(),
            _ when this == Organization => onOrganization(),
            _ => otherwise(Value)
        };

    public void Match(Action onInvitation, Action onOrganization, Action<string> otherwise)
    {
        if (this == Invitation) onInvitation();
        else if (this == Organization) onOrganization();
        else otherwise(Value);
    }
}
