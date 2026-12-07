using AmazonDetective.Models;

namespace AmazonDetective.Requests.GraphApi;

/// <summary>
/// The inputs of the StartMonitoringMember operation.
/// </summary>
public sealed record StartMonitoringMemberRequest
{
    public GraphMemberMonitoringstateRequest? Body { get; init; }
}
