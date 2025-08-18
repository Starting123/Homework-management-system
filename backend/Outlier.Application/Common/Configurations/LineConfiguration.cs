namespace Outlier.Application.Common.Configurations;

public class LineConfiguration : IServiceConfiguration
{
    public static string Key => "Line";

    public string ChannelAccessToken { get; init; }

    public Theme Theme { get; init; }
}

public record Theme(string PrimaryColor, string SecondaryColor);