using BalikMoSinta.Web.Data;
using BalikMoSinta.Web.Models;
using BalikMoSinta.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BalikMoSinta.Web.Controllers;

public class HomeController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var vm = new DashboardViewModel
        {
            LostCount = await context.LostReports.CountAsync(),
            FoundCount = await context.FoundItems.CountAsync(),
            ReturnedCount = await context.FoundItems.CountAsync(f => f.Status == FoundItemStatus.Returned),
            RecentFoundItems = await context.FoundItems
                .AsNoTracking()
                .Include(f => f.Category)
                .Include(f => f.Location)
                .Include(f => f.Images)
                .OrderByDescending(f => f.DateFound)
                .ThenByDescending(f => f.Id)
                .Take(6)
                .ToListAsync()
        };

        return View(vm);
    }

    public IActionResult Privacy()
    {
        return View();
    }
}
