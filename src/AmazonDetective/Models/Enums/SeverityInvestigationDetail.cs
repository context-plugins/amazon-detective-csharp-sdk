using System;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Enum;

namespace AmazonDetective.Models.Enums;

/// <summary>
/// Severity based on the likelihood and impact of the indicators of compromise discovered in the investigation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SeverityInvestigationDetail>))]
public sealed class SeverityInvestigationDetail : OpenStringEnum<SeverityInvestigationDetail>
{
    private SeverityInvestigationDetail(string value) : base(value)
    {
    }

    public static readonly SeverityInvestigationDetail Informational = new("INFORMATIONAL");

    public static readonly SeverityInvestigationDetail Low = new("LOW");

    public static readonly SeverityInvestigationDetail Medium = new("MEDIUM");

    public static readonly SeverityInvestigationDetail High = new("HIGH");

    public static readonly SeverityInvestigationDetail Critical = new("CRITICAL");

    public TResult Match<TResult>(Func<TResult> onInformational,
        Func<TResult> onLow,
        Func<TResult> onMedium,
        Func<TResult> onHigh,
        Func<TResult> onCritical,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Informational => onInformational(),
            _ when this == Low => onLow(),
            _ when this == Medium => onMedium(),
            _ when this == High => onHigh(),
            _ when this == Critical => onCritical(),
            _ => otherwise(Value)
        };

    public void Match(Action onInformational,
        Action onLow,
        Action onMedium,
        Action onHigh,
        Action onCritical,
        Action<string> otherwise)
    {
        if (this == Informational) onInformational();
        else if (this == Low) onLow();
        else if (this == Medium) onMedium();
        else if (this == High) onHigh();
        else if (this == Critical) onCritical();
        else otherwise(Value);
    }
}
