using AmazonDetective.Models;

namespace AmazonDetective.Requests.Organizations;

/// <summary>
/// The inputs of the DescribeOrganizationConfiguration operation.
/// </summary>
public sealed record DescribeOrganizationConfigurationRequest
{
    public OrgsDescribeOrganizationConfigurationRequest? Body { get; init; }
}
