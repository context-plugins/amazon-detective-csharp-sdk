using AmazonDetective.Models;

namespace AmazonDetective.Requests.Organizations;

/// <summary>
/// The inputs of the EnableOrganizationAdminAccount operation.
/// </summary>
public sealed record EnableOrganizationAdminAccountRequest
{
    public OrgsEnableAdminAccountRequest? Body { get; init; }
}
