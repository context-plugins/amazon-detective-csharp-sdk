using AmazonDetective.Models;

namespace AmazonDetective.Requests.Investigations;

/// <summary>
/// The inputs of the GetInvestigation operation.
/// </summary>
public sealed record GetInvestigationRequest
{
    public InvestigationsGetInvestigationRequest? Body { get; init; }
}
