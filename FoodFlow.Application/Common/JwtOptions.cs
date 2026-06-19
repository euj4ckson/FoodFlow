namespace FoodFlow.Application.Common;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "FoodFlow";
    public string Audience { get; set; } = "FoodFlow.Client";
    public string Key { get; set; } = string.Empty;
    public int ExpiresInMinutes { get; set; } = 480;
}
