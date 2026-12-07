using AmazonDetective.Models;

namespace AmazonDetective.Requests.Investigations;

/// <summary>
/// The inputs of the ListIndicators operation.
/// </summary>
public sealed record ListIndicatorsRequest
{
    public InvestigationsListIndicatorsRequest? Body { get; init; }
}
