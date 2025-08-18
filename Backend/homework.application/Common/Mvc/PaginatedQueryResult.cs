using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Outlier.Application.Common.Mvc;

public sealed class PaginatedQueryResult<T> : IActionResult
{
    public static readonly PaginatedQueryResult<T> Empty = new(Enumerable.Empty<T>(), 0);

    public PaginatedQueryResult(IEnumerable<T> data, long totalRecords)
    {
        this.Data = data;
        this.TotalRecords = totalRecords;
    }

    public IEnumerable<T> Data { get; }

    public long TotalRecords { get; }

    public Task ExecuteResultAsync(ActionContext context)
    {
        return context.HttpContext.Response.WriteAsJsonAsync(this);
    }
}