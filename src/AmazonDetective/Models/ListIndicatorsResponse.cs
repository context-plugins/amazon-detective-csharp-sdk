using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Extensions;
using AmazonDetective.Core.Models;

namespace AmazonDetective.Models;

public record ListIndicatorsResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the behavior graph.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GraphArn")]
    public string? GraphArn { get; init; }

    /// <summary>
    /// The investigation ID of the investigation report.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InvestigationId")]
    public string? InvestigationId { get; init; }

    /// <summary>
    /// Lists if there are more results available. The value of nextToken is a unique pagination token for each page. Repeat the call using the returned token to retrieve the next page. Keep all other arguments unchanged. Each pagination token expires after 24 hours. Using an expired pagination token will return a Validation Exception error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// Lists the indicators of compromise.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Indicators")]
    public IReadOnlyList<Indicator>? Indicators { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListIndicatorsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GraphArn.ValueEquals(other.GraphArn)
            && InvestigationId.ValueEquals(other.InvestigationId)
            && NextToken.ValueEquals(other.NextToken)
            && Indicators.ValueEquals(other.Indicators)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GraphArn);
        hash.AddValue(InvestigationId);
        hash.AddValue(NextToken);
        hash.AddValue(Indicators);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
