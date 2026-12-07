namespace AmazonDetective.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceRequest
{
    /// <summary>
    /// The ARN of the behavior graph for which to retrieve the tag values.
    /// </summary>
    public required string ResourceArn { get; init; }
}
