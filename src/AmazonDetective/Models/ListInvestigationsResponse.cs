using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Extensions;
using AmazonDetective.Core.Models;

namespace AmazonDetective.Models;

public record ListInvestigationsResponse
{
    /// <summary>
    /// Lists the summary of uncommon behavior or malicious activity which indicates a compromise.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InvestigationDetails")]
    public IReadOnlyList<InvestigationDetail>? InvestigationDetails { get; init; }

    /// <summary>
    /// Lists if there are more results available. The value of nextToken is a unique pagination token for each page. Repeat the call using the returned token to retrieve the next page. Keep all other arguments unchanged. Each pagination token expires after 24 hours.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListInvestigationsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InvestigationDetails.ValueEquals(other.InvestigationDetails)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InvestigationDetails);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
