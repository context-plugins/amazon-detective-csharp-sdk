using System;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Models;

namespace AmazonDetective.Models;

public record OrgsDescribeOrganizationConfigurationRequest
{
    /// <summary>
    /// The ARN of the organization behavior graph.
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
