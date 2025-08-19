using homework.application.Entities;
using homework.application.Infrastructure;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace homework.application.Features.Notification;

public partial class NotificationController
{
    [HttpGet("user-notifications/{userId}")]
    public async Task<IActionResult> GetUserNotifications(Guid userId, [FromQuery] bool? isRead = null, [FromQuery] NotificationType? type = null)
    {
        var query = new GetUserNotificationsQuery(userId, isRead, type);
        var result = await Mediator.Send(query);
        return result.Match(
            success => Ok(success),
            notFound => NotFound(notFound)
        );
    }

    [HttpGet("unread-count/{userId}")]
    public async Task<IActionResult> GetUnreadCount(Guid userId)
    {
        var query = new GetUnreadCountQuery(userId);
        var result = await Mediator.Send(query);
        return result.Match(
            success => Ok(success),
            notFound => NotFound(notFound)
        );
    }

    [HttpPut("mark-as-read/{notificationId}")]
    public async Task<IActionResult> MarkAsRead(Guid notificationId)
    {
        var command = new MarkAsReadCommand(notificationId);
        var result = await Mediator.Send(command);
        return result.Match(
            success => Ok(success),
            notFound => NotFound(notFound)
        );
    }

    [HttpPut("mark-all-as-read/{userId}")]
    public async Task<IActionResult> MarkAllAsRead(Guid userId)
    {
        var command = new MarkAllAsReadCommand(userId);
        var result = await Mediator.Send(command);
        return result.Match(
            success => Ok(success),
            notFound => NotFound(notFound)
        );
    }

    [HttpDelete("delete-notification/{notificationId}")]
    public async Task<IActionResult> DeleteNotification(Guid notificationId)
    {
        var command = new DeleteNotificationCommand(notificationId);
        var result = await Mediator.Send(command);
        return result.Match(
            success => Ok(success),
            notFound => NotFound(notFound)
        );
    }
}

public record GetUserNotificationsQuery(Guid UserId, bool? IsRead, NotificationType? Type) : IRequest<GetUserNotificationsResult>;
public record GetUnreadCountQuery(Guid UserId) : IRequest<GetUnreadCountResult>;
public record MarkAsReadCommand(Guid NotificationId) : IRequest<MarkAsReadResult>;
public record MarkAllAsReadCommand(Guid UserId) : IRequest<MarkAllAsReadResult>;
public record DeleteNotificationCommand(Guid NotificationId) : IRequest<DeleteNotificationResult>;

public abstract record GetUserNotificationsResult
{
    public sealed record Success(List<NotificationResponse> Notifications) : GetUserNotificationsResult;
    public sealed record NotFound : GetUserNotificationsResult;
}

public abstract record GetUnreadCountResult
{
    public sealed record Success(int Count) : GetUnreadCountResult;
    public sealed record NotFound : GetUnreadCountResult;
}

public abstract record MarkAsReadResult
{
    public sealed record Success : MarkAsReadResult;
    public sealed record NotFound : MarkAsReadResult;
}

public abstract record MarkAllAsReadResult
{
    public sealed record Success(int UpdatedCount) : MarkAllAsReadResult;
    public sealed record NotFound : MarkAllAsReadResult;
}

public abstract record DeleteNotificationResult
{
    public sealed record Success : DeleteNotificationResult;
    public sealed record NotFound : DeleteNotificationResult;
}

public record NotificationResponse(
    Guid Id,
    Guid UserId,
    Guid? SenderId,
    string? Title,
    string? Message,
    NotificationType Type,
    NotificationPriority Priority,
    DateTime CreatedAt,
    DateTime? ReadAt,
    bool IsRead,
    string? CodeRef,
    string? RelatedEntityId,
    string? RelatedEntityType,
    UserResponse? Sender
);

public record UserResponse(
    Guid Id,
    string? FirstName,
    string? LastName,
    string? LineUserId
);

internal sealed class GetUserNotificationsQueryHandler : IRequestHandler<GetUserNotificationsQuery, GetUserNotificationsResult>
{
    private readonly ApplicationDbContext _dbContext;

    public GetUserNotificationsQueryHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<GetUserNotificationsResult> Handle(GetUserNotificationsQuery request, CancellationToken cancellationToken)
    {
        var query = _dbContext.Notifications
            .Include(n => n.Sender)
            .Where(n => n.UserId == request.UserId && n.IsActive);

        if (request.IsRead.HasValue)
            query = query.Where(n => n.IsRead == request.IsRead.Value);

        if (request.Type.HasValue)
            query = query.Where(n => n.Type == request.Type.Value);

        var notifications = await query
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync(cancellationToken);

        if (!notifications.Any())
            return new GetUserNotificationsResult.NotFound();

        var responses = notifications.Select(MapToResponse).ToList();
        return new GetUserNotificationsResult.Success(responses);
    }

    private static NotificationResponse MapToResponse(Notification notification)
    {
        return new NotificationResponse(
            notification.Id,
            notification.UserId,
            notification.SenderId,
            notification.Title,
            notification.Message,
            notification.Type,
            notification.Priority,
            notification.CreatedAt,
            notification.ReadAt,
            notification.IsRead,
            notification.CodeRef,
            notification.RelatedEntityId,
            notification.RelatedEntityType,
            notification.Sender != null ? new UserResponse(
                notification.Sender.Id,
                notification.Sender.FirstName,
                notification.Sender.LastName,
                notification.Sender.LineUserId
            ) : null
        );
    }
}

internal sealed class GetUnreadCountQueryHandler : IRequestHandler<GetUnreadCountQuery, GetUnreadCountResult>
{
    private readonly ApplicationDbContext _dbContext;

    public GetUnreadCountQueryHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<GetUnreadCountResult> Handle(GetUnreadCountQuery request, CancellationToken cancellationToken)
    {
        var count = await _dbContext.Notifications
            .CountAsync(n => n.UserId == request.UserId && !n.IsRead && n.IsActive, cancellationToken);

        return new GetUnreadCountResult.Success(count);
    }
}

internal sealed class MarkAsReadCommandHandler : IRequestHandler<MarkAsReadCommand, MarkAsReadResult>
{
    private readonly ApplicationDbContext _dbContext;

    public MarkAsReadCommandHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<MarkAsReadResult> Handle(MarkAsReadCommand request, CancellationToken cancellationToken)
    {
        var notification = await _dbContext.Notifications
            .FirstOrDefaultAsync(n => n.Id == request.NotificationId && n.IsActive, cancellationToken);

        if (notification == null)
            return new MarkAsReadResult.NotFound();

        notification.MarkAsRead();
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new MarkAsReadResult.Success();
    }
}

internal sealed class MarkAllAsReadCommandHandler : IRequestHandler<MarkAllAsReadCommand, MarkAllAsReadResult>
{
    private readonly ApplicationDbContext _dbContext;

    public MarkAllAsReadCommandHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<MarkAllAsReadResult> Handle(MarkAllAsReadCommand request, CancellationToken cancellationToken)
    {
        var unreadNotifications = await _dbContext.Notifications
            .Where(n => n.UserId == request.UserId && !n.IsRead && n.IsActive)
            .ToListAsync(cancellationToken);

        if (!unreadNotifications.Any())
            return new MarkAllAsReadResult.NotFound();

        foreach (var notification in unreadNotifications)
        {
            notification.MarkAsRead();
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new MarkAllAsReadResult.Success(unreadNotifications.Count);
    }
}

internal sealed class DeleteNotificationCommandHandler : IRequestHandler<DeleteNotificationCommand, DeleteNotificationResult>
{
    private readonly ApplicationDbContext _dbContext;

    public DeleteNotificationCommandHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<DeleteNotificationResult> Handle(DeleteNotificationCommand request, CancellationToken cancellationToken)
    {
        var notification = await _dbContext.Notifications
            .FirstOrDefaultAsync(n => n.Id == request.NotificationId && n.IsActive, cancellationToken);

        if (notification == null)
            return new DeleteNotificationResult.NotFound();

        notification.IsActive = false;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new DeleteNotificationResult.Success();
    }
}
