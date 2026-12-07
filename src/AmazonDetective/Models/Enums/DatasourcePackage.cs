using System;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Enum;

namespace AmazonDetective.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<DatasourcePackage>))]
public sealed class DatasourcePackage : OpenStringEnum<DatasourcePackage>
{
    private DatasourcePackage(string value) : base(value)
    {
    }

    public static readonly DatasourcePackage DetectiveCore = new("DETECTIVE_CORE");

    public static readonly DatasourcePackage EksAudit = new("EKS_AUDIT");

    public static readonly DatasourcePackage AsffSecurityhubFinding = new("ASFF_SECURITYHUB_FINDING");

    public TResult Match<TResult>(Func<TResult> onDetectiveCore,
        Func<TResult> onEksAudit,
        Func<TResult> onAsffSecurityhubFinding,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DetectiveCore => onDetectiveCore(),
            _ when this == EksAudit => onEksAudit(),
            _ when this == AsffSecurityhubFinding => onAsffSecurityhubFinding(),
            _ => otherwise(Value)
        };

    public void Match(Action onDetectiveCore,
        Action onEksAudit,
        Action onAsffSecurityhubFinding,
        Action<string> otherwise)
    {
        if (this == DetectiveCore) onDetectiveCore();
        else if (this == EksAudit) onEksAudit();
        else if (this == AsffSecurityhubFinding) onAsffSecurityhubFinding();
        else otherwise(Value);
    }
}
