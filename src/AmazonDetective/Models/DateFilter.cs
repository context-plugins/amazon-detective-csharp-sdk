using System;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Models;

namespace AmazonDetective.Models;

public record DateFilter
{
    /// <summary>
    /// A timestamp representing the start of the time period from when data is filtered, including the start date.
    /// </summary>
    [JsonPropertyName("StartInclusive")]
    public required DateTimeOffset StartInclusive { get; init; }

    /// <summary>
    /// A timestamp representing the end date of the time period until when data is filtered, including the end date.
    /// </summary>
    [JsonPropertyName("EndInclusive")]
    public required DateTimeOffset EndInclusive { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
