using System.ComponentModel.DataAnnotations;

namespace homework.application.Entities;

public class Notification
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid? SenderId { get; set; }
    public string? Message { get; set; }
    public string? Title { get; set; }
    public NotificationType Type { get; set; } = NotificationType.General;
    public NotificationPriority Priority { get; set; } = NotificationPriority.Normal;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReadAt { get; set; }
    public bool IsRead { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public string? CodeRef { get; set; }
    public string? RelatedEntityId { get; set; }
    public string? RelatedEntityType { get; set; }

    // Navigation properties
    public virtual User User { get; set; }
    public virtual User? Sender { get; set; }

    public Notification()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        IsActive = true;
    }

    public static Notification Create(Guid userId, string message, string? codeRef = null, Guid? senderId = null)
    {
        return new Notification
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            SenderId = senderId,
            Message = message,
            CodeRef = codeRef,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };
    }

    public static Notification CreateBuddyNotification(Guid userId, string message, string buddyCode, Guid senderId)
    {
        return new Notification
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            SenderId = senderId,
            Message = message,
            CodeRef = buddyCode,
            Type = NotificationType.Buddy,
            Priority = NotificationPriority.High,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };
    }

    public static Notification CreateHomeworkReminder(Guid userId, string homeworkName, DateTime dueDate)
    {
        return new Notification
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = "การบ้านใกล้ถึงกำหนดส่ง",
            Message = $"การบ้าน '{homeworkName}' ใกล้ถึงกำหนดส่งแล้ว (กำหนดส่ง: {dueDate:dd/MM/yyyy HH:mm})",
            Type = NotificationType.Homework,
            Priority = NotificationPriority.High,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };
    }

    public void MarkAsRead()
    {
        IsRead = true;
        ReadAt = DateTime.UtcNow;
    }

    public void MarkAsUnread()
    {
        IsRead = false;
        ReadAt = null;
    }
}

public enum NotificationType
{
    General = 0,
    Buddy = 1,
    Homework = 2,
    System = 3
}

public enum NotificationPriority
{
    Low = 0,
    Normal = 1,
    High = 2,
    Urgent = 3
}