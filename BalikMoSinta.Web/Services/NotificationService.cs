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
        context.Notifications.Add(new Notification
        {
            UserId = userId,
            Message = message.Length > 500 ? message[..500] : message,
            IsRead = false,
            DateCreated = DateTime.Now
        });
    }
}
