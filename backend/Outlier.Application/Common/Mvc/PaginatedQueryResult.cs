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

    /// <summary>
    /// Executes the result operation of the action method asynchronously. This method is called by MVC to process
    /// the result of an action method.
    /// </summary>
    /// <param name="context">The context in which the result is executed. The context information includes
    /// information about the action that was executed and request information.</param>
    /// <returns>A task that represents the asynchronous execute operation.</returns>
    public Task ExecuteResultAsync(ActionContext context)
    {
        return context.HttpContext.Response.WriteAsJsonAsync(this);
    }
}