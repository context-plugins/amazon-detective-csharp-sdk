using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Extensions;
using AmazonDetective.Core.Models;

namespace AmazonDetective.Models;

public record GetMembersResponse
{
    /// <summary>
    /// The member account details that Detective is returning in response to the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MemberDetails")]
    public IReadOnlyList<MemberDetail>? MemberDetails { get; init; }

    /// <summary>
    /// The requested member accounts for which Detective was unable to return member details. For each account, provides the reason why the request could not be processed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnprocessedAccounts")]
    public IReadOnlyList<UnprocessedAccount>? UnprocessedAccounts { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetMembersResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MemberDetails.ValueEquals(other.MemberDetails)
            && UnprocessedAccounts.ValueEquals(other.UnprocessedAccounts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MemberDetails);
        hash.AddValue(UnprocessedAccounts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
