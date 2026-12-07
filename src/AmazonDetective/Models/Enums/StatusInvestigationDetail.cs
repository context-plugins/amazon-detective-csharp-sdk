using System;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Enum;

namespace AmazonDetective.Models.Enums;

/// <summary>
/// Status based on the completion status of the investigation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusInvestigationDetail>))]
public sealed class StatusInvestigationDetail : OpenStringEnum<StatusInvestigationDetail>
{
    private StatusInvestigationDetail(string value) : base(value)
    {
    }

    public static readonly StatusInvestigationDetail Running = new("RUNNING");

    public static readonly StatusInvestigationDetail Failed = new("FAILED");

    public static readonly StatusInvestigationDetail Successful = new("SUCCESSFUL");

    public TResult Match<TResult>(Func<TResult> onRunning,
        Func<TResult> onFailed,
        Func<TResult> onSuccessful,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Running => onRunning(),
            _ when this == Failed => onFailed(),
            _ when this == Successful => onSuccessful(),
            _ => otherwise(Value)
        };

    public void Match(Action onRunning, Action onFailed, Action onSuccessful, Action<string> otherwise)
    {
        if (this == Running) onRunning();
        else if (this == Failed) onFailed();
        else if (this == Successful) onSuccessful();
        else otherwise(Value);
    }
}
