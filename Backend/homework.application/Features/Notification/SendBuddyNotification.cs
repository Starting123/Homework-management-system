using homework.application.Entities;
using homework.application.Infrastructure;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace homework.application.Features.Notification;

public partial class NotificationController : ApiControllerBase<NotificationController>
{
    [HttpPost("send-buddy-notification")]
    public async Task<IActionResult> SendBuddyNotification([FromBody] SendBuddyNotificationRequest request)
    {
        var command = new SendBuddyNotificationCommand(
            request.SenderId,
            request.BuddyCode,
            request.Message
        );
        
        var result = await Mediator.Send(command);
        return result.Match(
            success => Ok(success),
            error => BadRequest(error)
        );
    }

    [HttpPost("send-homework-reminder")]
    public async Task<IActionResult> SendHomeworkReminder([FromBody] SendHomeworkReminderRequest request)
    {
        var command = new SendHomeworkReminderCommand(
            request.UserId,
            request.HomeworkName,
            request.DueDate
        );
        
        var result = await Mediator.Send(command);
        return result.Match(
            success => Ok(success),
            error => BadRequest(error)
        );
    }
}

public record SendBuddyNotificationRequest(
    Guid SenderId,
    string BuddyCode,
    string Message
);

public record SendHomeworkReminderRequest(
    Guid UserId,
    string HomeworkName,
    DateTime DueDate
);

public record SendBuddyNotificationCommand(
    Guid SenderId,
    string BuddyCode,
    string Message
) : IRequest<SendBuddyNotificationResult>;

public record SendHomeworkReminderCommand(
    Guid UserId,
    string HomeworkName,
    DateTime DueDate
) : IRequest<SendHomeworkReminderResult>;

public abstract record SendBuddyNotificationResult
{
    public sealed record Success(SendBuddyNotificationResponse Response) : SendBuddyNotificationResult;
    public sealed record SenderNotFound : SendBuddyNotificationResult;
    public sealed record BuddyNotFound : SendBuddyNotificationResult;
    public sealed record ValidationError(string Message) : SendBuddyNotificationResult;
}

public abstract record SendHomeworkReminderResult
{
    public sealed record Success(SendHomeworkReminderResponse Response) : SendHomeworkReminderResult;
    public sealed record UserNotFound : SendHomeworkReminderResult;
    public sealed record ValidationError(string Message) : SendHomeworkReminderResult;
}

public record SendBuddyNotificationResponse(
    Guid NotificationId,
    Guid RecipientId,
    string Message,
    string BuddyCode,
    DateTime SentAt
);

public record SendHomeworkReminderResponse(
    Guid NotificationId,
    Guid UserId,
    string Title,
    string Message,
    DateTime SentAt
);

internal sealed class SendBuddyNotificationCommandHandler : IRequestHandler<SendBuddyNotificationCommand, SendBuddyNotificationResult>
{
    private readonly ApplicationDbContext _dbContext;

    public SendBuddyNotificationCommandHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<SendBuddyNotificationResult> Handle(SendBuddyNotificationCommand request, CancellationToken cancellationToken)
    {
        // Validate sender exists and is active
        var sender = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Id == request.SenderId && u.IsActive, cancellationToken);
        
        if (sender == null)
            return new SendBuddyNotificationResult.SenderNotFound();

        // Find buddy relationship by code
        var buddy = await _dbContext.Buddies
            .Include(b => b.User1)
            .Include(b => b.User2)
            .FirstOrDefaultAsync(b => b.CodeRef == request.BuddyCode && b.IsActive, cancellationToken);
        
        if (buddy == null)
            return new SendBuddyNotificationResult.BuddyNotFound();

        // Determine recipient (the other user in the buddy relationship)
        Guid recipientId;
        if (buddy.User1Id == request.SenderId)
        {
            recipientId = buddy.User2Id;
        }
        else if (buddy.User2Id == request.SenderId)
        {
            recipientId = buddy.User1Id;
        }
        else
        {
            return new SendBuddyNotificationResult.ValidationError("ผู้ส่งไม่ใช่สมาชิกของ Buddy relationship นี้");
        }

        // Validate recipient exists and is active
        var recipient = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Id == recipientId && u.IsActive, cancellationToken);
        
        if (recipient == null)
            return new SendBuddyNotificationResult.BuddyNotFound();

        try
        {
            // Create notification
            var notification = Notification.CreateBuddyNotification(
                recipientId,
                request.Message,
                request.BuddyCode,
                request.SenderId
            );

            _dbContext.Notifications.Add(notification);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var response = new SendBuddyNotificationResponse(
                notification.Id,
                recipientId,
                notification.Message,
                notification.CodeRef,
                notification.CreatedAt
            );

            return new SendBuddyNotificationResult.Success(response);
        }
        catch (Exception ex)
        {
            return new SendBuddyNotificationResult.ValidationError($"เกิดข้อผิดพลาดในการส่งการแจ้งเตือน: {ex.Message}");
        }
    }
}

internal sealed class SendHomeworkReminderCommandHandler : IRequestHandler<SendHomeworkReminderCommand, SendHomeworkReminderResult>
{
    private readonly ApplicationDbContext _dbContext;

    public SendHomeworkReminderCommandHandler(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<SendHomeworkReminderResult> Handle(SendHomeworkReminderCommand request, CancellationToken cancellationToken)
    {
        // Validate user exists and is active
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId && u.IsActive, cancellationToken);
        
        if (user == null)
            return new SendHomeworkReminderResult.UserNotFound();

        try
        {
            // Create homework reminder notification
            var notification = Notification.CreateHomeworkReminder(
                request.UserId,
                request.HomeworkName,
                request.DueDate
            );

            _dbContext.Notifications.Add(notification);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var response = new SendHomeworkReminderResponse(
                notification.Id,
                notification.UserId,
                notification.Title,
                notification.Message,
                notification.CreatedAt
            );

            return new SendHomeworkReminderResult.Success(response);
        }
        catch (Exception ex)
        {
            return new SendHomeworkReminderResult.ValidationError($"เกิดข้อผิดพลาดในการส่งการแจ้งเตือน: {ex.Message}");
        }
    }
}
