using BalikMoSinta.Web.Data;
using BalikMoSinta.Web.Models;
using BalikMoSinta.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BalikMoSinta.Web.Controllers;

[Authorize]
public class MyController(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager) : Controller
{
    public async Task<IActionResult> Posts()
    {
        var currentUserId = userManager.GetUserId(User)!;

        var foundItems = await context.FoundItems
            .AsNoTracking()
            .Include(f => f.Category)
            .Include(f => f.Location)
            .Include(f => f.Claims)
            .Where(f => f.UserId == currentUserId)
            .OrderByDescending(f => f.DateFound)
            .ThenByDescending(f => f.Id)
            .ToListAsync();

        var lostReports = await context.LostReports
            .AsNoTracking()
            .Include(l => l.Category)
            .Include(l => l.Location)
            .Where(l => l.UserId == currentUserId)
            .OrderByDescending(l => l.DateLost)
            .ThenByDescending(l => l.Id)
            .ToListAsync();

        return View(new MyPostsViewModel
        {
            FoundItems = foundItems,
            LostReports = lostReports
        });
    }

    public async Task<IActionResult> Claims()
    {
        var currentUserId = userManager.GetUserId(User)!;

        var claims = await context.Claims
            .AsNoTracking()
            .Include(c => c.FoundItem)
                .ThenInclude(f => f!.Category)
            .Include(c => c.FoundItem)
                .ThenInclude(f => f!.Location)
            .Where(c => c.ClaimantUserId == currentUserId)
            .OrderByDescending(c => c.DateSubmitted)
            .ToListAsync();

        return View(claims);
    }
}
