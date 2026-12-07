using System;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Enum;

namespace AmazonDetective.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<DatasourcePackageIngestStates>))]
public sealed class DatasourcePackageIngestStates : OpenStringEnum<DatasourcePackageIngestStates>
{
    private DatasourcePackageIngestStates(string value) : base(value)
    {
    }

    public static readonly DatasourcePackageIngestStates Started = new("STARTED");

    public static readonly DatasourcePackageIngestStates Stopped = new("STOPPED");

    public static readonly DatasourcePackageIngestStates Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onStarted,
        Func<TResult> onStopped,
        Func<TResult> onDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Started => onStarted(),
            _ when this == Stopped => onStopped(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onStarted, Action onStopped, Action onDisabled, Action<string> otherwise)
    {
        if (this == Started) onStarted();
        else if (this == Stopped) onStopped();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
