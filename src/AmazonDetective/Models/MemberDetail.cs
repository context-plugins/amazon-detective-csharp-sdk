using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Extensions;
using AmazonDetective.Core.Models;
using AmazonDetective.Models.Enums;

namespace AmazonDetective.Models;

public record MemberDetail
{
    /// <summary>
    /// The Amazon Web Services account identifier for the member account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountId")]
    public string? AccountId { get; init; }

    /// <summary>
    /// The Amazon Web Services account root user email address for the member account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmailAddress")]
    public string? EmailAddress { get; init; }

    /// <summary>
    /// The ARN of the behavior graph.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GraphArn")]
    public string? GraphArn { get; init; }

    /// <summary>
    /// The Amazon Web Services account identifier of the administrator account for the behavior graph.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MasterId")]
    public string? MasterId { get; init; }

    /// <summary>
    /// The Amazon Web Services account identifier of the administrator account for the behavior graph.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdministratorId")]
    public string? AdministratorId { get; init; }

    /// <summary>
    /// The current membership status of the member account. The status can have one of the following values: INVITED - For invited accounts only. Indicates that the member was sent an invitation but has not yet responded. VERIFICATION_IN_PROGRESS - For invited accounts only, indicates that Detective is verifying that the account identifier and email address provided for the member account match. If they do match, then Detective sends the invitation. If the email address and account identifier don't match, then the member cannot be added to the behavior graph. For organization accounts in the organiza
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public Status? Status { get; init; }

    /// <summary>
    /// For member accounts with a status of ACCEPTED_BUT_DISABLED, the reason that the member account is not enabled. The reason can have one of the following values: VOLUME_TOO_HIGH - Indicates that adding the member account would cause the data volume for the behavior graph to be too high. VOLUME_UNKNOWN - Indicates that Detective is unable to verify the data volume for the member account. This is usually because the member account is not enrolled in Amazon GuardDuty.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisabledReason")]
    public DisabledReason? DisabledReason { get; init; }

    /// <summary>
    /// For invited accounts, the date and time that Detective sent the invitation to the account. The value is an ISO8601 formatted string. For example, 2021-08-18T16:35:56.284Z.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InvitedTime")]
    public DateTimeOffset? InvitedTime { get; init; }

    /// <summary>
    /// The date and time that the member account was last updated. The value is an ISO8601 formatted string. For example, 2021-08-18T16:35:56.284Z.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdatedTime")]
    public DateTimeOffset? UpdatedTime { get; init; }

    /// <summary>
    /// The data volume in bytes per day for the member account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VolumeUsageInBytes")]
    public int? VolumeUsageInBytes { get; init; }

    /// <summary>
    /// The data and time when the member account data volume was last updated. The value is an ISO8601 formatted string. For example, 2021-08-18T16:35:56.284Z.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VolumeUsageUpdatedTime")]
    public DateTimeOffset? VolumeUsageUpdatedTime { get; init; }

    /// <summary>
    /// The member account data volume as a percentage of the maximum allowed data volume. 0 indicates 0 percent, and 100 indicates 100 percent. Note that this is not the percentage of the behavior graph data volume. For example, the data volume for the behavior graph is 80 GB per day. The maximum data volume is 160 GB per day. If the data volume for the member account is 40 GB per day, then PercentOfGraphUtilization is 25. It represents 25% of the maximum allowed data volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PercentOfGraphUtilization")]
    public double? PercentOfGraphUtilization { get; init; }

    /// <summary>
    /// The date and time when the graph utilization percentage was last updated. The value is an ISO8601 formatted string. For example, 2021-08-18T16:35:56.284Z.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PercentOfGraphUtilizationUpdatedTime")]
    public DateTimeOffset? PercentOfGraphUtilizationUpdatedTime { get; init; }

    /// <summary>
    /// The type of behavior graph membership. For an organization account in the organization behavior graph, the type is ORGANIZATION. For an account that was invited to a behavior graph, the type is INVITATION.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InvitationType")]
    public InvitationType? InvitationType { get; init; }

    /// <summary>
    /// Details on the volume of usage for each data source package in a behavior graph.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VolumeUsageByDatasourcePackage")]
    public IReadOnlyDictionary<string, DatasourcePackageUsageInfo>? VolumeUsageByDatasourcePackage
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The state of a data source package for the behavior graph.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatasourcePackageIngestStates")]
    public IReadOnlyDictionary<string, DatasourcePackageIngestStates>? DatasourcePackageIngestStates
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MemberDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountId.ValueEquals(other.AccountId)
            && EmailAddress.ValueEquals(other.EmailAddress)
            && GraphArn.ValueEquals(other.GraphArn)
            && MasterId.ValueEquals(other.MasterId)
            && AdministratorId.ValueEquals(other.AdministratorId)
            && Status.ValueEquals(other.Status)
            && DisabledReason.ValueEquals(other.DisabledReason)
            && InvitedTime.ValueEquals(other.InvitedTime)
            && UpdatedTime.ValueEquals(other.UpdatedTime)
            && VolumeUsageInBytes.ValueEquals(other.VolumeUsageInBytes)
            && VolumeUsageUpdatedTime.ValueEquals(other.VolumeUsageUpdatedTime)
            && PercentOfGraphUtilization.ValueEquals(other.PercentOfGraphUtilization)
            && PercentOfGraphUtilizationUpdatedTime.ValueEquals(other.PercentOfGraphUtilizationUpdatedTime)
            && InvitationType.ValueEquals(other.InvitationType)
            && VolumeUsageByDatasourcePackage.ValueEquals(other.VolumeUsageByDatasourcePackage)
            && DatasourcePackageIngestStates.ValueEquals(other.DatasourcePackageIngestStates)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountId);
        hash.AddValue(EmailAddress);
        hash.AddValue(GraphArn);
        hash.AddValue(MasterId);
        hash.AddValue(AdministratorId);
        hash.AddValue(Status);
        hash.AddValue(DisabledReason);
        hash.AddValue(InvitedTime);
        hash.AddValue(UpdatedTime);
        hash.AddValue(VolumeUsageInBytes);
        hash.AddValue(VolumeUsageUpdatedTime);
        hash.AddValue(PercentOfGraphUtilization);
        hash.AddValue(PercentOfGraphUtilizationUpdatedTime);
        hash.AddValue(InvitationType);
        hash.AddValue(VolumeUsageByDatasourcePackage);
        hash.AddValue(DatasourcePackageIngestStates);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
