using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Extensions;
using AmazonDetective.Core.Models;

namespace AmazonDetective.Models;

public record BatchGetMembershipDatasourcesResponse
{
    /// <summary>
    /// Details on the data source package history for an member of the behavior graph.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MembershipDatasources")]
    public IReadOnlyList<MembershipDatasources>? MembershipDatasources { get; init; }

    /// <summary>
    /// Graphs that data source package information could not be retrieved for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnprocessedGraphs")]
    public IReadOnlyList<UnprocessedGraph>? UnprocessedGraphs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetMembershipDatasourcesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MembershipDatasources.ValueEquals(other.MembershipDatasources)
            && UnprocessedGraphs.ValueEquals(other.UnprocessedGraphs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MembershipDatasources);
        hash.AddValue(UnprocessedGraphs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
