using AmazonDetective.Models;

namespace AmazonDetective.Requests.DataSources;

/// <summary>
/// The inputs of the BatchGetMembershipDatasources operation.
/// </summary>
public sealed record BatchGetMembershipDatasourcesRequest
{
    public MembershipDatasourcesGetRequest? Body { get; init; }
}
