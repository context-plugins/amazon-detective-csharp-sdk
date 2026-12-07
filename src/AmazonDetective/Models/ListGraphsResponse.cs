using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Extensions;
using AmazonDetective.Core.Models;

namespace AmazonDetective.Models;

public record ListGraphsResponse
{
    /// <summary>
    /// A list of behavior graphs that the account is an administrator account for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GraphList")]
    public IReadOnlyList<Graph>? GraphList { get; init; }

    /// <summary>
    /// If there are more behavior graphs remaining in the results, then this is the pagination token to use to request the next page of behavior graphs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListGraphsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GraphList.ValueEquals(other.GraphList)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GraphList);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
