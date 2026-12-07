using System;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Enum;

namespace AmazonDetective.Models.Enums;

/// <summary>
/// Type of entity. For example, Amazon Web Services accounts, such as an IAM user and/or IAM role.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EntityType>))]
public sealed class EntityType : OpenStringEnum<EntityType>
{
    private EntityType(string value) : base(value)
    {
    }

    public static readonly EntityType IamRole = new("IAM_ROLE");

    public static readonly EntityType IamUser = new("IAM_USER");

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
