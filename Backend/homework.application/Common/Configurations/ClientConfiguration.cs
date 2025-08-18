namespace Outlier.Application.Common.Configurations;

public class ClientConfiguration : IServiceConfiguration
{
    public static string Key => "Client";

    public Uri WebUrl { get; init; }

    public string Domain { get; init; }

    public Path Path { get; init; }
}

public record Path(
    string Home,
    string ReceiptUpload,
    string ReceiptHistory,
    string RecepitRejectReason,
    string Redeem,
    string RedeemHistory);