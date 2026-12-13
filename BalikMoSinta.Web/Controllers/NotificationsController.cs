using BalikMoSinta.Web.Data;
using BalikMoSinta.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BalikMoSinta.Web.Controllers;

[Authorize]
public class NotificationsController(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var currentUserId = userManager.GetUserId(User)!;

        var notifications = await context.Notifications
            .AsNoTracking()
            .Where(n => n.UserId == currentUserId)
            .OrderBy(n => n.IsRead)
            .ThenByDescending(n => n.DateCreated)
            .ToListAsync();

        return View(notifications);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Open(int id)
    {
        var notification = await context.Notifications
            .FirstOrDefaultAsync(n => n.Id == id);

        if (notification == null)
        {
            return NotFound();
        }

        var currentUserId = userManager.GetUserId(User)!;
        if (notification.UserId != currentUserId)
        {
            return Forbid();
        }

        if (!notification.IsRead)
        {
            notification.IsRead = true;
            await context.SaveChangesAsync();
        }

        return notification.TargetType switch
        {
            NotificationTargetType.FoundItemDetails when notification.FoundItemId.HasValue =>
                RedirectToAction("Details", "FoundItems", new { id = notification.FoundItemId.Value }),
            NotificationTargetType.ReviewClaims when notification.FoundItemId.HasValue =>
                RedirectToAction("Review", "Claims", new { foundItemId = notification.FoundItemId.Value }),
            _ => RedirectToAction(nameof(Index))
        };
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        var notification = await context.Notifications.FindAsync(id);
        if (notification == null)
        {
            return NotFound();
        }

        var currentUserId = userManager.GetUserId(User)!;
        if (notification.UserId != currentUserId)
        {
            return Forbid();
        }

        if (!notification.IsRead)
        {
            notification.IsRead = true;
            await context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAllAsRead()
    {
        var currentUserId = userManager.GetUserId(User)!;

        var unread = await context.Notifications
            .Where(n => n.UserId == currentUserId && !n.IsRead)
            .ToListAsync();

        if (unread.Count > 0)
        {
            foreach (var notification in unread)
            {
                notification.IsRead = true;
            }

            await context.SaveChangesAsync();
            TempData["Success"] = "All notifications marked as read.";
        }

        return RedirectToAction(nameof(Index));
    }
}
