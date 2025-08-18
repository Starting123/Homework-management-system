namespace Outlier.Application.Common.Constants;

public static class FileTypeConstant
{
    public static bool IsImage(string contentType)
    {
        return contentType switch
        {
            "image/jpeg" => true,
            "image/png" => true,
            "image/gif" => true,
            "image/bmp" => true,
            "image/x-icon" => true,
            "image/svg+xml" => true,
            "image/tiff" => true,
            "image/webp" => true,
            "image/avif" => true,
            _ => false,
        };
    }

    public const string ImageFileErrorMessage = "File type must be jpeg, png, gif, bmp, x-icon, svg+xml, tiff, webp, and avif";

    public static bool IsHtml(string contentType)
    {
        return contentType switch
        {
            "text/html" => true,
            _ => false,
        };
    }

    public const string HtmlFileErrorMessage = "File type must be html";

    public static bool IsCsv(string contentType)
    {
        return contentType switch
        {
            "text/csv" => true,
            _ => false,
        };
    }

    public const string CsvFileErrorMessage = "File type must be csv";
}