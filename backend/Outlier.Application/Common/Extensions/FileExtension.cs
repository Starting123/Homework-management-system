using Microsoft.AspNetCore.Http;

namespace Outlier.Application.Common.Extensions;

public static class FileExtension
{
    public static void Create(IFormFile file, string path)
    {
        var fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "files", path);

        var stream = file.OpenReadStream();

        using (FileStream outputFileStream = new FileStream(fullPath, FileMode.Create))
        {
            stream.CopyTo(outputFileStream);
        }
    }

    public static void Delete(string path)
    {
        var fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "files", path);

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
    }
}