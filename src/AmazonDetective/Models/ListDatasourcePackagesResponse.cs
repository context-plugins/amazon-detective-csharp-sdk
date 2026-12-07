using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Extensions;
using AmazonDetective.Core.Models;

namespace AmazonDetective.Models;

public record ListDatasourcePackagesResponse
{
    /// <summary>
    /// Details on the data source packages active in the behavior graph.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatasourcePackages")]
    public IReadOnlyDictionary<string, DatasourcePackageIngestDetail>? DatasourcePackages
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// For requests to get the next page of results, the pagination token that was returned with the previous set of results. The initial request does not include a pagination token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListDatasourcePackagesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DatasourcePackages.ValueEquals(other.DatasourcePackages)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DatasourcePackages);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
