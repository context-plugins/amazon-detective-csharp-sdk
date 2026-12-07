using System;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Models;
using AmazonDetective.Models.Enums;

namespace AmazonDetective.Models;

public record GetInvestigationResponse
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
    /// The unique Amazon Resource Name (ARN). Detective supports IAM user ARNs and IAM role ARNs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EntityArn")]
    public string? EntityArn { get; init; }

    /// <summary>
    /// Type of entity. For example, Amazon Web Services accounts, such as an IAM user and/or IAM role.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EntityType")]
    public EntityType? EntityType { get; init; }

    /// <summary>
    /// The creation time of the investigation report in UTC time stamp format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedTime")]
    public DateTimeOffset? CreatedTime { get; init; }

    /// <summary>
    /// The start date and time used to set the scope time within which you want to generate the investigation report. The value is an UTC ISO8601 formatted string. For example, 2021-08-18T16:35:56.284Z.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScopeStartTime")]
    public DateTimeOffset? ScopeStartTime { get; init; }

    /// <summary>
    /// The data and time when the investigation began. The value is an UTC ISO8601 formatted string. For example, 2021-08-18T16:35:56.284Z.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScopeEndTime")]
    public DateTimeOffset? ScopeEndTime { get; init; }

    /// <summary>
    /// The status based on the completion status of the investigation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAmazonDetectiveInvestigationsApi? Status { get; init; }

    /// <summary>
    /// The severity assigned is based on the likelihood and impact of the indicators of compromise discovered in the investigation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Severity")]
    public Severity? Severity { get; init; }

    /// <summary>
    /// The current state of the investigation. An archived investigation indicates that you have completed reviewing the investigation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public State? State { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
