using MediatR;
using Microsoft.AspNetCore.Http;
using Outlier.Application.Common.Exceptions;
using Outlier.Application.Common.Helper;

namespace Outlier.Application.Middlewares;

public class ErrorHandlingMiddleware : IMiddleware
{
    private readonly IMediator mediator;

    public ErrorHandlingMiddleware(IMediator mediator)
    {
        this.mediator = mediator;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            if (ex is ExceptionWithDetail exWithDetal)
            {
                await this.mediator.Publish(
                    new WriteErrorWithDetailLogCommand(exWithDetal),
                    CancellationToken.None);
            }
            else
            {
                await this.mediator.Publish(
                    new WriteErrorLogCommand(ex),
                    CancellationToken.None);
            }

            throw;
        }
    }
}