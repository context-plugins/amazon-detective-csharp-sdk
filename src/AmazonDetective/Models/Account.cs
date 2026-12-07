using System;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Models;

namespace AmazonDetective.Models;

public record Account
{
    /// <summary>
    /// The account identifier of the Amazon Web Services account.
    /// </summary>
    [JsonPropertyName("AccountId")]
    public required string AccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services account root user email address for the Amazon Web Services account.
    /// </summary>
    [JsonPropertyName("EmailAddress")]
    public required string EmailAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
