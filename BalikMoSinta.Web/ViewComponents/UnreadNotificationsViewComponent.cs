using BalikMoSinta.Web.Data;
using BalikMoSinta.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BalikMoSinta.Web.ViewComponents;

public class UnreadNotificationsViewComponent(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var unreadCount = 0;

        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = userManager.GetUserId(HttpContext.User);
            if (!string.IsNullOrEmpty(userId))
            {
                unreadCount = await context.Notifications
                    .AsNoTracking()
                    .CountAsync(n => n.UserId == userId && !n.IsRead);
            }
        }

        return View(unreadCount);
    }
}
