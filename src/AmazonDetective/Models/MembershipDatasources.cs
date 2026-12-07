using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Extensions;
using AmazonDetective.Core.Models;

namespace AmazonDetective.Models;

public record MembershipDatasources
{
    /// <summary>
    /// The account identifier of the Amazon Web Services account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountId")]
    public string? AccountId { get; init; }

    /// <summary>
    /// The ARN of the organization behavior graph.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GraphArn")]
    public string? GraphArn { get; init; }

    /// <summary>
    /// Details on when a data source package was added to a behavior graph.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatasourcePackageIngestHistory")]
    public IReadOnlyDictionary<string, TimestampForCollection>? DatasourcePackageIngestHistory
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MembershipDatasources? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountId.ValueEquals(other.AccountId)
            && GraphArn.ValueEquals(other.GraphArn)
            && DatasourcePackageIngestHistory.ValueEquals(other.DatasourcePackageIngestHistory)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountId);
        hash.AddValue(GraphArn);
        hash.AddValue(DatasourcePackageIngestHistory);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
