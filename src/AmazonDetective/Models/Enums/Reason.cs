using System;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Enum;

namespace AmazonDetective.Models.Enums;

/// <summary>
/// Details the reason the IP address was flagged as suspicious.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Reason>))]
public sealed class Reason : OpenStringEnum<Reason>
{
    private Reason(string value) : base(value)
    {
    }

    public static readonly Reason AwsThreatIntelligence = new("AWS_THREAT_INTELLIGENCE");

    public TResult Match<TResult>(Func<TResult> onAwsThreatIntelligence, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsThreatIntelligence => onAwsThreatIntelligence(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsThreatIntelligence, Action<string> otherwise)
    {
        if (this == AwsThreatIntelligence) onAwsThreatIntelligence();
        else otherwise(Value);
    }
}
