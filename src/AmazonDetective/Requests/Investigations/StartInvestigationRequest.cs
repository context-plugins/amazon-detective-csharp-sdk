using AmazonDetective.Models;

namespace AmazonDetective.Requests.Investigations;

/// <summary>
/// The inputs of the StartInvestigation operation.
/// </summary>
public sealed record StartInvestigationRequest
{
    public InvestigationsStartInvestigationRequest? Body { get; init; }
}
