using AmazonDetective.Models;

namespace AmazonDetective.Requests.Organizations;

/// <summary>
/// The inputs of the UpdateOrganizationConfiguration operation.
/// </summary>
public sealed record UpdateOrganizationConfigurationRequest
{
    public OrgsUpdateOrganizationConfigurationRequest? Body { get; init; }
}
