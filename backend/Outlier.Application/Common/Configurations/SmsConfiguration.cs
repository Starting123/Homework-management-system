namespace Outlier.Application.Common.Configurations;

public class SmsConfiguration : IServiceConfiguration
{
    public static string Key => "Sms";

    public string Url { get; init; }

    public string Username { get; init; }

    public string Password { get; init; }

    public string Sender { get; init; }
}