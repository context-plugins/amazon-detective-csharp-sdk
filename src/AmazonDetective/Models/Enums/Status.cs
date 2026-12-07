using System;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Enum;

namespace AmazonDetective.Models.Enums;

/// <summary>
/// The current membership status of the member account. The status can have one of the following values: INVITED - For invited accounts only. Indicates that the member was sent an invitation but has not yet responded. VERIFICATION_IN_PROGRESS - For invited accounts only, indicates that Detective is verifying that the account identifier and email address provided for the member account match. If they do match, then Detective sends the invitation. If the email address and account identifier don't match, then the member cannot be added to the behavior graph. For organization accounts in the organiza
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Invited = new("INVITED");

    public static readonly Status VerificationInProgress = new("VERIFICATION_IN_PROGRESS");

    public static readonly Status VerificationFailed = new("VERIFICATION_FAILED");

    public static readonly Status Enabled = new("ENABLED");

    public static readonly Status AcceptedButDisabled = new("ACCEPTED_BUT_DISABLED");

    public TResult Match<TResult>(Func<TResult> onInvited,
        Func<TResult> onVerificationInProgress,
        Func<TResult> onVerificationFailed,
        Func<TResult> onEnabled,
        Func<TResult> onAcceptedButDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Invited => onInvited(),
            _ when this == VerificationInProgress => onVerificationInProgress(),
            _ when this == VerificationFailed => onVerificationFailed(),
            _ when this == Enabled => onEnabled(),
            _ when this == AcceptedButDisabled => onAcceptedButDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onInvited,
        Action onVerificationInProgress,
        Action onVerificationFailed,
        Action onEnabled,
        Action onAcceptedButDisabled,
        Action<string> otherwise)
    {
        if (this == Invited) onInvited();
        else if (this == VerificationInProgress) onVerificationInProgress();
        else if (this == VerificationFailed) onVerificationFailed();
        else if (this == Enabled) onEnabled();
        else if (this == AcceptedButDisabled) onAcceptedButDisabled();
        else otherwise(Value);
    }
}
