using System;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Enum;

namespace AmazonDetective.Models.Enums;

/// <summary>
/// The current state of the investigation. An archived investigation indicates that you have completed reviewing the investigation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<State>))]
public sealed class State : OpenStringEnum<State>
{
    private State(string value) : base(value)
    {
    }

    public static readonly State Active = new("ACTIVE");

    public static readonly State Archived = new("ARCHIVED");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onArchived, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Archived => onArchived(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onArchived, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Archived) onArchived();
        else otherwise(Value);
    }
}
