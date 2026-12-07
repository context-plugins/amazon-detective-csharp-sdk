using System;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Models;
using AmazonDetective.Models.Enums;

namespace AmazonDetective.Models;

public record InvestigationDetail
{
    /// <summary>
    /// The investigation ID of the investigation report.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InvestigationId")]
    public string? InvestigationId { get; init; }

    /// <summary>
    /// Severity based on the likelihood and impact of the indicators of compromise discovered in the investigation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Severity")]
    public SeverityInvestigationDetail? Severity { get; init; }

    /// <summary>
    /// Status based on the completion status of the investigation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusInvestigationDetail? Status { get; init; }

    /// <summary>
    /// The current state of the investigation. An archived investigation indicates you have completed reviewing the investigation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateVariantIuhtwm? State { get; init; }

    /// <summary>
    /// The time stamp of the creation time of the investigation report. The value is an UTC ISO8601 formatted string. For example, 2021-08-18T16:35:56.284Z.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedTime")]
    public DateTimeOffset? CreatedTime { get; init; }

    /// <summary>
    /// The unique Amazon Resource Name (ARN) of the IAM user and IAM role.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EntityArn")]
    public string? EntityArn { get; init; }

    /// <summary>
    /// Type of entity. For example, Amazon Web Services accounts, such as IAM user and role.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EntityType")]
    public EntityTypeInvestigationDetail? EntityType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
