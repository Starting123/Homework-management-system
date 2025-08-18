using BarcodeStandard;
using QRCoder;

namespace Outlier.Application.Common.Extensions;

public static class GeneratorExtension
{
    public static string Number() =>
        new Random().Next(1000, 10000).ToString();

    public static string Text(int length)
    {
        var random = new Random();
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        char[] stringChars = new char[length];

        for (int i = 0; i < length; i++)
        {
            stringChars[i] = chars[random.Next(chars.Length)];
        }

        return new string(stringChars);
    }

    public static void QrCode(string code, string outputPath)
    {
        using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
        using (QRCodeData qrCodeData = qrGenerator.CreateQrCode(code, QRCodeGenerator.ECCLevel.Q))
        using (PngByteQRCode qrCode = new PngByteQRCode(qrCodeData))
        {
            byte[] qrCodeImage = qrCode.GetGraphic(20);
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, outputPath);

            File.WriteAllBytes(filePath, qrCodeImage);
        }
    }

    public static void Barcode(string code, string outputPath)
    {

        var barcode = new Barcode();

        barcode.Encode(BarcodeStandard.Type.Code128, code, 300, 100);

        barcode.SaveImage(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, outputPath), SaveTypes.Png);
    }
}