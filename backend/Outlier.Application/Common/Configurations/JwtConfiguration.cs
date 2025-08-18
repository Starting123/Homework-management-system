namespace Outlier.Application.Common.Configurations;

public class JwtConfiguration : IServiceConfiguration
{
    public static string Key => "Jwt";

    public Jwt User { get; init; }

    public Jwt Admin { get; init; }
}

public record Jwt(
    string Secret,
    string Issuer,
    string Audience,
    int ExpireDays);