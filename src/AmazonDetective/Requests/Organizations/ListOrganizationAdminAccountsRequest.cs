using AmazonDetective.Models;

namespace AmazonDetective.Requests.Organizations;

/// <summary>
/// The inputs of the ListOrganizationAdminAccounts operation.
/// </summary>
public sealed record ListOrganizationAdminAccountsRequest
{
    public OrgsAdminAccountslistRequest? Body { get; init; }
}
