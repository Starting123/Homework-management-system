using System.Text.Json;

namespace Outlier.Application.Common.Exceptions;

public sealed class ExceptionWithDetail : Exception
{
    public string? Detail { get; }

    public ExceptionWithDetail(string? message, dynamic detail)
        : base(message)
    {
        this.Detail = JsonSerializer.Serialize(detail);
    }

    public ExceptionWithDetail(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}