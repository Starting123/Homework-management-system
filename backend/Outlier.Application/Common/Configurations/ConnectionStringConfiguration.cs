namespace Outlier.Application.Common.Configurations;

public class ConnectionStringConfiguration : IServiceConfiguration
{
    public static string Key => "ConnectionStrings";

    public string DefaultConnection { get; init; }
}