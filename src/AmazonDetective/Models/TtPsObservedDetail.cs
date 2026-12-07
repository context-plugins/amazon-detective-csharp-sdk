using System.Text.Json.Serialization;
using AmazonDetective.Core.Models;

namespace AmazonDetective.Models;

public record TtPsObservedDetail
{
    /// <summary>
    /// The tactic used, identified by the investigation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tactic")]
    public string? Tactic { get; init; }

    /// <summary>
    /// The technique used, identified by the investigation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Technique")]
    public string? Technique { get; init; }

    /// <summary>
    /// The procedure used, identified by the investigation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Procedure")]
    public string? Procedure { get; init; }

    /// <summary>
    /// The IP address where the tactics, techniques, and procedure (TTP) was observed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpAddress")]
    public string? IpAddress { get; init; }

    /// <summary>
    /// The name of the API where the tactics, techniques, and procedure (TTP) was observed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("APIName")]
    public string? ApiName { get; init; }

    /// <summary>
    /// The total number of successful API requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("APISuccessCount")]
    public int? ApiSuccessCount { get; init; }

    /// <summary>
    /// The total number of failed API requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("APIFailureCount")]
    public int? ApiFailureCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
