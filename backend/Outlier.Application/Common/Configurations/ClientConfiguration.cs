namespace Outlier.Application.Common.Configurations;

public class ClientConfiguration : IServiceConfiguration
{
    public static string Key => "Client";

    public Uri Url { get; init; }

    public string Domain { get; init; }

    public Path Path { get; init; }
}

public record Path(
    string ReceiptUpload,
    string ReceiptHistory,
    string Redeem,
    string RedeemHistory);