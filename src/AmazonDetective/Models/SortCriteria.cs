using System.Text.Json.Serialization;
using AmazonDetective.Core.Models;
using AmazonDetective.Models.Enums;

namespace AmazonDetective.Models;

public record SortCriteria
{
    /// <summary>
    /// Represents the Field attribute to sort investigations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Field")]
    public Field? Field { get; init; }

    /// <summary>
    /// The order by which the sorted findings are displayed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SortOrder")]
    public SortOrder? SortOrder { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
