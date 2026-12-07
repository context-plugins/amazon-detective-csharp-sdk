using System;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Models;

namespace AmazonDetective.Models;

public record InvestigationsStartInvestigationRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the behavior graph.
    /// </summary>
    [JsonPropertyName("GraphArn")]
    public required string GraphArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique Amazon Resource Name (ARN) of the IAM user and IAM role.
    /// </summary>
    [JsonPropertyName("EntityArn")]
    public required string EntityArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The data and time when the investigation began. The value is an UTC ISO8601 formatted string. For example, 2021-08-18T16:35:56.284Z.
    /// </summary>
    [JsonPropertyName("ScopeStartTime")]
    public required DateTimeOffset ScopeStartTime { get; init; }

    /// <summary>
    /// The data and time when the investigation ended. The value is an UTC ISO8601 formatted string. For example, 2021-08-18T16:35:56.284Z.
    /// </summary>
    [JsonPropertyName("ScopeEndTime")]
    public required DateTimeOffset ScopeEndTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
