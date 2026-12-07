using System;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Models;

namespace AmazonDetective.Models;

public record GraphRemovalRequest
{
    /// <summary>
    /// The ARN of the behavior graph to disable.
    /// </summary>
    [JsonPropertyName("GraphArn")]
    public required string GraphArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
