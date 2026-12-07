using AmazonDetective.Models;

namespace AmazonDetective.Requests.Investigations;

/// <summary>
/// The inputs of the UpdateInvestigationState operation.
/// </summary>
public sealed record UpdateInvestigationStateRequest
{
    public InvestigationsUpdateInvestigationStateRequest? Body { get; init; }
}
