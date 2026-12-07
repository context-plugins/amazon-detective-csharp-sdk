using System;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Models;

namespace AmazonDetective.Models;

public record StringFilter
{
    /// <summary>
    /// The string filter value.
    /// </summary>
    [JsonPropertyName("Value")]
    public required string Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
