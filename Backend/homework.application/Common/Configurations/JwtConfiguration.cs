namespace Outlier.Application.Common.Configurations;

public class JwtConfiguration : IServiceConfiguration
{
    public static string Key => "Jwt";

    public string Secret { get; init; }

    public string Issuer { get; init; }

    public string Audience { get; init; }

    public int ExpireDays { get; init; }
}