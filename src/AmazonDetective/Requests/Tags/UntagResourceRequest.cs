using System.Collections.Generic;

namespace AmazonDetective.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// The ARN of the behavior graph to remove the tags from.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// The tag keys of the tags to remove from the behavior graph. You can remove up to 50 tags at a time.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
