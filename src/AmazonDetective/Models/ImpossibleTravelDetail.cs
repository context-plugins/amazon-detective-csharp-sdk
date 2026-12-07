using System.Text.Json.Serialization;
using AmazonDetective.Core.Models;

namespace AmazonDetective.Models;

public record ImpossibleTravelDetail
{
    /// <summary>
    /// IP address where the resource was first used in the impossible travel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartingIpAddress")]
    public string? StartingIpAddress { get; init; }

    /// <summary>
    /// IP address where the resource was last used in the impossible travel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndingIpAddress")]
    public string? EndingIpAddress { get; init; }

    /// <summary>
    /// Location where the resource was first used in the impossible travel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartingLocation")]
    public string? StartingLocation { get; init; }

    /// <summary>
    /// Location where the resource was last used in the impossible travel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndingLocation")]
    public string? EndingLocation { get; init; }

    /// <summary>
    /// Returns the time difference between the first and last timestamp the resource was used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HourlyTimeDelta")]
    public int? HourlyTimeDelta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
