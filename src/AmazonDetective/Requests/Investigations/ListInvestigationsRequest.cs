using AmazonDetective.Models;

namespace AmazonDetective.Requests.Investigations;

/// <summary>
/// The inputs of the ListInvestigations operation.
/// </summary>
public sealed record ListInvestigationsRequest
{
    public InvestigationsListInvestigationsRequest? Body { get; init; }
}
