using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Extensions;
using AmazonDetective.Core.Models;

namespace AmazonDetective.Models;

public record GraphMembersRemovalRequest
{
    /// <summary>
    /// The ARN of the behavior graph to remove members from.
    /// </summary>
    [JsonPropertyName("GraphArn")]
    public required string GraphArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of Amazon Web Services account identifiers for the member accounts to remove from the behavior graph. You can remove up to 50 member accounts at a time.
    /// </summary>
    [JsonPropertyName("AccountIds")]
    public required IReadOnlyList<string> AccountIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GraphMembersRemovalRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GraphArn.ValueEquals(other.GraphArn)
            && AccountIds.ValueEquals(other.AccountIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GraphArn);
        hash.AddValue(AccountIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
