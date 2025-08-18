using MediatR;
using Microsoft.Extensions.Logging;
using Outlier.Application.Common.Exceptions;
using Outlier.Application.Entities;
using Outlier.Application.Infrastructure;

namespace Outlier.Application.Common.Helper;

public record WriteErrorLogCommand(
    Exception ex,
    UserId? userId = null)
    : INotification;

public record WriteErrorWithDetailLogCommand(
    ExceptionWithDetail ex,
    UserId? userId = null)
    : INotification;

internal sealed class WriteErrorLogHandler(
    OutlierDbContext dbContext,
    ILogger<WriteErrorLogHandler> logger)
    : INotificationHandler<WriteErrorLogCommand>
{
    public async Task Handle(
        WriteErrorLogCommand command,
        CancellationToken cancellationToken)
    {
        logger.LogError(command.ex, command.ex.Message);

        var logError =
            new Error(
                command.ex.Message,
                command.ex.StackTrace,
                null,
                ErrorSite.Server,
                command.userId);

        dbContext.Error.Add(logError);

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}

internal sealed class WriteErrorWithDetailLogHandler(
    OutlierDbContext dbContext,
    ILogger<WriteErrorWithDetailLogHandler> logger)
    : INotificationHandler<WriteErrorWithDetailLogCommand>
{
    public async Task Handle(
        WriteErrorWithDetailLogCommand command,
        CancellationToken cancellationToken)
    {
        logger.LogError(command.ex, command.ex.Message);

        var logError =
            new Error(
                command.ex.Message,
                command.ex.StackTrace,
                command.ex.Detail,
                ErrorSite.Server,
                command.userId);

        dbContext.Error.Add(logError);

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}