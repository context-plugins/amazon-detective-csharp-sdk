using System;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Enum;

namespace AmazonDetective.Models.Enums;

/// <summary>
/// Details on which data source packages are ingested for a member account.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DatasourcePackageIngestState>))]
public sealed class DatasourcePackageIngestState : OpenStringEnum<DatasourcePackageIngestState>
{
    private DatasourcePackageIngestState(string value) : base(value)
    {
    }

    public static readonly DatasourcePackageIngestState Started = new("STARTED");

    public static readonly DatasourcePackageIngestState Stopped = new("STOPPED");

    public static readonly DatasourcePackageIngestState Disabled = new("DISABLED");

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
