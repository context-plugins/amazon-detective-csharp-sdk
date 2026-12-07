using System.Text.Json.Serialization;
using AmazonDetective.Core.Models;

namespace AmazonDetective.Models;

public record NewUserAgentDetail
{
    /// <summary>
    /// New user agent which accessed the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserAgent")]
    public string? UserAgent { get; init; }

    /// <summary>
    /// Checks if the user agent is new for the entire account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsNewForEntireAccount")]
    public bool? IsNewForEntireAccount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
