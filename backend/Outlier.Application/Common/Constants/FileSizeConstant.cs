namespace Outlier.Application.Common.Constants;

public static class ImageFileSizeConstant
{
    public const int MinImageFileSize = 1;

    public const int MaxImageFileSize = 10485760;

    public const string ImageErrorMessage = "Image size must be between 1 and 10 MB";
}

public static class HtmlFileSizeConstant
{
    public const int MinImageFileSize = 1;

    public const int MaxImageFileSize = 10485760;

    public const string ImageErrorMessage = "Image size must be between 1 and 10 MB";
}

public static class CsvFileSizeConstant
{
    public const int MinImageFileSize = 1;

    public const int MaxImageFileSize = 20971520;

    public const string ImageErrorMessage = "Csv size must be between 1 and 20 MB";
}