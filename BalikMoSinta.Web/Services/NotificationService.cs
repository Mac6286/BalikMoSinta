using BalikMoSinta.Web.Data;
using BalikMoSinta.Web.Models;

namespace BalikMoSinta.Web.Services;

/// <summary>
/// Queues in-app notifications on the DbContext so callers can save them atomically with entity changes.
/// </summary>
public class NotificationService(ApplicationDbContext context)
{
    public void Queue(string userId, string message)
    {
        Queue(userId, message, null, null);
    }

    public void Queue(
        string userId,
        string message,
        NotificationTargetType targetType,
        int foundItemId)
    {
        Queue(userId, message, (NotificationTargetType?)targetType, foundItemId);
    }

    private void Queue(
        string userId,
        string message,
        NotificationTargetType? targetType,
        int? foundItemId)
    {
        context.Notifications.Add(new Notification
        {
            UserId = userId,
            Message = message.Length > 500 ? message[..500] : message,
            IsRead = false,
            DateCreated = DateTime.Now,
            TargetType = targetType,
            FoundItemId = foundItemId
        });
    }
}
