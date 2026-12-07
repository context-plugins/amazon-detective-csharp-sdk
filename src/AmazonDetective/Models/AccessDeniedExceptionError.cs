using System.Text.Json.Serialization;
using AmazonDetective.Core.Models;
using AmazonDetective.Models.Enums;

namespace AmazonDetective.Models;

public record AccessDeniedExceptionError
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Message")]
    public string? Message { get; init; }

    /// <summary>
    /// The SDK default error code associated with the access denied exception.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorCode")]
    public ErrorCode? ErrorCode { get; init; }

    /// <summary>
    /// The SDK default explanation of why access was denied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorCodeReason")]
    public string? ErrorCodeReason { get; init; }

    /// <summary>
    /// The error code associated with the access denied exception.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubErrorCode")]
    public SubErrorCode? SubErrorCode { get; init; }

    /// <summary>
    /// An explanation of why access was denied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubErrorCodeReason")]
    public string? SubErrorCodeReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
