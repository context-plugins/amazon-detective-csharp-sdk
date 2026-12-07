using AmazonDetective.Models;

namespace AmazonDetective.Requests.Members;

/// <summary>
/// The inputs of the StartMonitoringMember2 operation.
/// </summary>
public sealed record StartMonitoringMember2Request
{
    public GraphMemberMonitoringstateRequest? Body { get; init; }
}
