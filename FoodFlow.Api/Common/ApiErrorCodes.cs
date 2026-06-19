namespace FoodFlow.Api.Common;

public static class ApiErrorCodes
{
    public const string ValidationError = "validation_error";
    public const string BusinessRuleViolation = "business_rule_violation";
    public const string NotFound = "not_found";
    public const string Unauthorized = "unauthorized";
    public const string Forbidden = "forbidden";
    public const string InvalidOperation = "invalid_operation";
    public const string InternalError = "internal_error";
}
