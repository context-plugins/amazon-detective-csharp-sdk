using System;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Enum;

namespace AmazonDetective.Models.Enums;

/// <summary>
/// Represents the Field attribute to sort investigations.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Field>))]
public sealed class Field : OpenStringEnum<Field>
{
    private Field(string value) : base(value)
    {
    }

    public static readonly Field Severity = new("SEVERITY");

    public static readonly Field Status = new("STATUS");

    public static readonly Field CreatedTime = new("CREATED_TIME");

    public TResult Match<TResult>(Func<TResult> onSeverity,
        Func<TResult> onStatus,
        Func<TResult> onCreatedTime,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Severity => onSeverity(),
            _ when this == Status => onStatus(),
            _ when this == CreatedTime => onCreatedTime(),
            _ => otherwise(Value)
        };

    public void Match(Action onSeverity, Action onStatus, Action onCreatedTime, Action<string> otherwise)
    {
        if (this == Severity) onSeverity();
        else if (this == Status) onStatus();
        else if (this == CreatedTime) onCreatedTime();
        else otherwise(Value);
    }
}
