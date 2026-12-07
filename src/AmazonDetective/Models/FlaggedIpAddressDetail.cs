using System.Text.Json.Serialization;
using AmazonDetective.Core.Models;
using AmazonDetective.Models.Enums;

namespace AmazonDetective.Models;

public record FlaggedIpAddressDetail
{
    /// <summary>
    /// IP address of the suspicious entity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpAddress")]
    public string? IpAddress { get; init; }

    /// <summary>
    /// Details the reason the IP address was flagged as suspicious.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Reason")]
    public Reason? Reason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
