using System;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Enum;

namespace AmazonDetective.Models.Enums;

/// <summary>
/// Type of entity. For example, Amazon Web Services accounts, such as IAM user and role.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EntityTypeInvestigationDetail>))]
public sealed class EntityTypeInvestigationDetail : OpenStringEnum<EntityTypeInvestigationDetail>
{
    private EntityTypeInvestigationDetail(string value) : base(value)
    {
    }

    public static readonly EntityTypeInvestigationDetail IamRole = new("IAM_ROLE");

    public static readonly EntityTypeInvestigationDetail IamUser = new("IAM_USER");

    public TResult Match<TResult>(Func<TResult> onIamRole, Func<TResult> onIamUser, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IamRole => onIamRole(),
            _ when this == IamUser => onIamUser(),
            _ => otherwise(Value)
        };

    public void Match(Action onIamRole, Action onIamUser, Action<string> otherwise)
    {
        if (this == IamRole) onIamRole();
        else if (this == IamUser) onIamUser();
        else otherwise(Value);
    }
}
