using System;
using System.Text.Json.Serialization;
using AmazonDetective.Core.Enum;

namespace AmazonDetective.Models.Enums;

/// <summary>
/// The error code associated with the validation failure.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ErrorCodeVariantYtrbxl>))]
public sealed class ErrorCodeVariantYtrbxl : OpenStringEnum<ErrorCodeVariantYtrbxl>
{
    private ErrorCodeVariantYtrbxl(string value) : base(value)
    {
    }

    public static readonly ErrorCodeVariantYtrbxl InvalidGraphArn = new("INVALID_GRAPH_ARN");

    public static readonly ErrorCodeVariantYtrbxl InvalidRequestBody = new("INVALID_REQUEST_BODY");

    public static readonly ErrorCodeVariantYtrbxl InternalError = new("INTERNAL_ERROR");

    public TResult Match<TResult>(Func<TResult> onInvalidGraphArn,
        Func<TResult> onInvalidRequestBody,
        Func<TResult> onInternalError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InvalidGraphArn => onInvalidGraphArn(),
            _ when this == InvalidRequestBody => onInvalidRequestBody(),
            _ when this == InternalError => onInternalError(),
            _ => otherwise(Value)
        };

    public void Match(Action onInvalidGraphArn,
        Action onInvalidRequestBody,
        Action onInternalError,
        Action<string> otherwise)
    {
        if (this == InvalidGraphArn) onInvalidGraphArn();
        else if (this == InvalidRequestBody) onInvalidRequestBody();
        else if (this == InternalError) onInternalError();
        else otherwise(Value);
    }
}
