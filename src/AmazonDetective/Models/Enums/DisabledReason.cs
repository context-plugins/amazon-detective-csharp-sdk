using System;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Enum;

namespace AmazonDetective.Models.Enums;

/// <summary>
/// For member accounts with a status of ACCEPTED_BUT_DISABLED, the reason that the member account is not enabled. The reason can have one of the following values: VOLUME_TOO_HIGH - Indicates that adding the member account would cause the data volume for the behavior graph to be too high. VOLUME_UNKNOWN - Indicates that Detective is unable to verify the data volume for the member account. This is usually because the member account is not enrolled in Amazon GuardDuty.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DisabledReason>))]
public sealed class DisabledReason : OpenStringEnum<DisabledReason>
{
    private DisabledReason(string value) : base(value)
    {
    }

    public static readonly DisabledReason VolumeTooHigh = new("VOLUME_TOO_HIGH");

    public static readonly DisabledReason VolumeUnknown = new("VOLUME_UNKNOWN");

    public TResult Match<TResult>(Func<TResult> onVolumeTooHigh,
        Func<TResult> onVolumeUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VolumeTooHigh => onVolumeTooHigh(),
            _ when this == VolumeUnknown => onVolumeUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onVolumeTooHigh, Action onVolumeUnknown, Action<string> otherwise)
    {
        if (this == VolumeTooHigh) onVolumeTooHigh();
        else if (this == VolumeUnknown) onVolumeUnknown();
        else otherwise(Value);
    }
}
