namespace Outlier.Application.Common.Configurations;

public class RabbitMQConfiguration : IServiceConfiguration
{
    public static string Key => "RabbitMQ";

    public string EndPoint { get; init; }

    public string Username { get; init; }

    public string Password { get; init; }
}