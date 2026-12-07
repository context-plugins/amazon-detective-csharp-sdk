using System.Text.Json.Serialization;
using AmazonDetective.Core.Models;

namespace AmazonDetective.Models;

public record IndicatorDetail
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TTPsObservedDetail")]
    public TtPsObservedDetail? TtPsObservedDetail { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImpossibleTravelDetail")]
    public ImpossibleTravelDetail? ImpossibleTravelDetail { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FlaggedIpAddressDetail")]
    public FlaggedIpAddressDetail? FlaggedIpAddressDetail { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NewGeolocationDetail")]
    public NewGeolocationDetail? NewGeolocationDetail { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NewAsoDetail")]
    public NewAsoDetail? NewAsoDetail { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NewUserAgentDetail")]
    public NewUserAgentDetail? NewUserAgentDetail { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RelatedFindingDetail")]
    public RelatedFindingDetail? RelatedFindingDetail { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RelatedFindingGroupDetail")]
    public RelatedFindingGroupDetail? RelatedFindingGroupDetail { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
