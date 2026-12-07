using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Extensions;
using AmazonDetective.Core.Models;
using AmazonDetective.Models.Enums;

namespace AmazonDetective.Models;

public record GraphDatasourcesUpdateRequest
{
    /// <summary>
    /// The ARN of the behavior graph.
    /// </summary>
    [JsonPropertyName("GraphArn")]
    public required string GraphArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The data source package to start for the behavior graph.
    /// </summary>
    [JsonPropertyName("DatasourcePackages")]
    public required IReadOnlyList<DatasourcePackage> DatasourcePackages
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GraphDatasourcesUpdateRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GraphArn.ValueEquals(other.GraphArn)
            && DatasourcePackages.ValueEquals(other.DatasourcePackages)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GraphArn);
        hash.AddValue(DatasourcePackages);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
