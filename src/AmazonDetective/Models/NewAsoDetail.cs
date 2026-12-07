using System.Text.Json.Serialization;
using AmazonDetective.Core.Models;

namespace AmazonDetective.Models;

public record NewAsoDetail
{
    /// <summary>
    /// Details about the new Autonomous System Organization (ASO).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Aso")]
    public string? Aso { get; init; }

    /// <summary>
    /// Checks if the Autonomous System Organization (ASO) is new for the entire account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsNewForEntireAccount")]
    public bool? IsNewForEntireAccount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
