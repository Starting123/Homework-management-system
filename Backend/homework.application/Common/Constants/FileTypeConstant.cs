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

    public const string FileTypeErrorMessage = "File type must be jpeg, png, gif, bmp, x-icon, svg+xml, tiff, webp, and avif";
}