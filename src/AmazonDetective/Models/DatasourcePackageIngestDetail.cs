using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Extensions;
using AmazonDetective.Core.Models;
using AmazonDetective.Models.Enums;

namespace AmazonDetective.Models;

public record DatasourcePackageIngestDetail
{
    /// <summary>
    /// Details on which data source packages are ingested for a member account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatasourcePackageIngestState")]
    public DatasourcePackageIngestState? DatasourcePackageIngestState { get; init; }

    /// <summary>
    /// The date a data source package was enabled for this account
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastIngestStateChange")]
    public IReadOnlyDictionary<string, TimestampForCollection>? LastIngestStateChange
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DatasourcePackageIngestDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DatasourcePackageIngestState.ValueEquals(other.DatasourcePackageIngestState)
            && LastIngestStateChange.ValueEquals(other.LastIngestStateChange)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DatasourcePackageIngestState);
        hash.AddValue(LastIngestStateChange);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
