using System;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Enum;

namespace AmazonDetective.Models.Enums;

/// <summary>
/// The type of indicator.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IndicatorType>))]
public sealed class IndicatorType : OpenStringEnum<IndicatorType>
{
    private IndicatorType(string value) : base(value)
    {
    }

    public static readonly IndicatorType TtpObserved = new("TTP_OBSERVED");

    public static readonly IndicatorType ImpossibleTravel = new("IMPOSSIBLE_TRAVEL");

    public static readonly IndicatorType FlaggedIpAddress = new("FLAGGED_IP_ADDRESS");

    public static readonly IndicatorType NewGeolocation = new("NEW_GEOLOCATION");

    public static readonly IndicatorType NewAso = new("NEW_ASO");

    public static readonly IndicatorType NewUserAgent = new("NEW_USER_AGENT");

    public static readonly IndicatorType RelatedFinding = new("RELATED_FINDING");

    public static readonly IndicatorType RelatedFindingGroup = new("RELATED_FINDING_GROUP");

    public TResult Match<TResult>(Func<TResult> onTtpObserved,
        Func<TResult> onImpossibleTravel,
        Func<TResult> onFlaggedIpAddress,
        Func<TResult> onNewGeolocation,
        Func<TResult> onNewAso,
        Func<TResult> onNewUserAgent,
        Func<TResult> onRelatedFinding,
        Func<TResult> onRelatedFindingGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TtpObserved => onTtpObserved(),
            _ when this == ImpossibleTravel => onImpossibleTravel(),
            _ when this == FlaggedIpAddress => onFlaggedIpAddress(),
            _ when this == NewGeolocation => onNewGeolocation(),
            _ when this == NewAso => onNewAso(),
            _ when this == NewUserAgent => onNewUserAgent(),
            _ when this == RelatedFinding => onRelatedFinding(),
            _ when this == RelatedFindingGroup => onRelatedFindingGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onTtpObserved,
        Action onImpossibleTravel,
        Action onFlaggedIpAddress,
        Action onNewGeolocation,
        Action onNewAso,
        Action onNewUserAgent,
        Action onRelatedFinding,
        Action onRelatedFindingGroup,
        Action<string> otherwise)
    {
        if (this == TtpObserved) onTtpObserved();
        else if (this == ImpossibleTravel) onImpossibleTravel();
        else if (this == FlaggedIpAddress) onFlaggedIpAddress();
        else if (this == NewGeolocation) onNewGeolocation();
        else if (this == NewAso) onNewAso();
        else if (this == NewUserAgent) onNewUserAgent();
        else if (this == RelatedFinding) onRelatedFinding();
        else if (this == RelatedFindingGroup) onRelatedFindingGroup();
        else otherwise(Value);
    }
}
