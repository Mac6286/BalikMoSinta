using BalikMoSinta.Web.Data;
using BalikMoSinta.Web.Models;
using BalikMoSinta.Web.Services;
using BalikMoSinta.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BalikMoSinta.Web.Controllers;

public class LostReportsController(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager,
    ImageService imageService) : Controller
{
    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var reports = await context.LostReports
            .AsNoTracking()
            .Include(l => l.Category)
            .Include(l => l.Location)
            .Include(l => l.Images)
            .OrderByDescending(l => l.DateLost)
            .ThenByDescending(l => l.Id)
            .ToListAsync();

        return View(reports);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var report = await context.LostReports
            .AsNoTracking()
            .Include(l => l.Category)
            .Include(l => l.Location)
            .Include(l => l.Images)
            .Include(l => l.User)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (report == null)
        {
            return NotFound();
        }

        var currentUserId = userManager.GetUserId(User);
        var isOwner = currentUserId != null && report.UserId == currentUserId;

        var possibleMatches = await context.FoundItems
            .AsNoTracking()
            .Include(f => f.Category)
            .Include(f => f.Location)
            .Include(f => f.Images)
            .Where(f => f.CategoryId == report.CategoryId
                     && f.LocationId == report.LocationId
                     && f.Status == FoundItemStatus.Available)
            .OrderByDescending(f => f.DateFound)
            .ToListAsync();

        var vm = new LostReportDetailsViewModel
        {
            Report = report,
            IsOwner = isOwner,
            ReporterName = report.User?.FullName ?? "PUP User",
            PossibleMatches = possibleMatches
        };

        return View(vm);
    }

    [Authorize]
    public async Task<IActionResult> Create()
    {
        await PopulateDropdownsAsync();
        return View(new LostReportFormViewModel { DateLost = DateTime.Today });
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LostReportFormViewModel model)
    {
        var (savedPaths, imageError) = await imageService.SaveImagesAsync(model.Photos);
        if (imageError != null)
        {
            ModelState.AddModelError(nameof(model.Photos), imageError);
        }

        if (!ModelState.IsValid)
        {
            imageService.DeleteFiles(savedPaths);
            await PopulateDropdownsAsync(model.CategoryId, model.LocationId);
            return View(model);
        }

        var currentUserId = userManager.GetUserId(User)!;

        var report = new LostReport
        {
            UserId = currentUserId,
            CategoryId = model.CategoryId,
            LocationId = model.LocationId,
            Title = model.Title.Trim(),
            Description = model.Description.Trim(),
            DateLost = model.DateLost.Date,
            Status = LostReportStatus.Open,
            Images = savedPaths.Select(p => new ItemImage { FilePath = p }).ToList()
        };

        context.LostReports.Add(report);
        await context.SaveChangesAsync();

        TempData["Success"] = "Lost report submitted successfully.";
        return RedirectToAction(nameof(Details), new { id = report.Id });
    }

    [Authorize]
    public async Task<IActionResult> Edit(int id)
    {
        var report = await context.LostReports
            .Include(l => l.Images)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (report == null)
        {
            return NotFound();
        }

        var currentUserId = userManager.GetUserId(User);
        if (report.UserId != currentUserId)
        {
            return Forbid();
        }

        if (report.Status == LostReportStatus.Resolved)
        {
            TempData["Error"] = "A resolved lost report cannot be edited.";
            return RedirectToAction(nameof(Details), new { id = report.Id });
        }

        await PopulateDropdownsAsync(report.CategoryId, report.LocationId);

        var vm = new LostReportFormViewModel
        {
            Id = report.Id,
            Title = report.Title,
            Description = report.Description,
            CategoryId = report.CategoryId,
            LocationId = report.LocationId,
            DateLost = report.DateLost,
            ExistingImages = report.Images.ToList()
        };

        return View(vm);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, LostReportFormViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        var report = await context.LostReports
            .Include(l => l.Images)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (report == null)
        {
            return NotFound();
        }

        var currentUserId = userManager.GetUserId(User);
        if (report.UserId != currentUserId)
        {
            return Forbid();
        }

        if (report.Status == LostReportStatus.Resolved)
        {
            TempData["Error"] = "A resolved lost report cannot be edited.";
            return RedirectToAction(nameof(Details), new { id = report.Id });
        }

        var imagesToRemove = report.Images
            .Where(img => model.RemoveImageIds.Contains(img.Id))
            .ToList();
        var remainingCount = report.Images.Count - imagesToRemove.Count;

        var (savedPaths, imageError) = await imageService.SaveImagesAsync(model.Photos, remainingCount);
        if (imageError != null)
        {
            ModelState.AddModelError(nameof(model.Photos), imageError);
        }

        if (!ModelState.IsValid)
        {
            imageService.DeleteFiles(savedPaths);
            model.ExistingImages = report.Images.ToList();
            await PopulateDropdownsAsync(model.CategoryId, model.LocationId);
            return View(model);
        }

        report.Title = model.Title.Trim();
        report.Description = model.Description.Trim();
        report.CategoryId = model.CategoryId;
        report.LocationId = model.LocationId;
        report.DateLost = model.DateLost.Date;

        if (imagesToRemove.Count > 0)
        {
            imageService.DeleteFiles(imagesToRemove.Select(i => i.FilePath));
            context.ItemImages.RemoveRange(imagesToRemove);
        }

        foreach (var path in savedPaths)
        {
            report.Images.Add(new ItemImage { FilePath = path });
        }

        await context.SaveChangesAsync();

        TempData["Success"] = "Lost report updated successfully.";
        return RedirectToAction(nameof(Details), new { id = report.Id });
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkResolved(int id)
    {
        var report = await context.LostReports.FindAsync(id);
        if (report == null)
        {
            return NotFound();
        }

        var currentUserId = userManager.GetUserId(User);
        if (report.UserId != currentUserId)
        {
            return Forbid();
        }

        if (report.Status != LostReportStatus.Resolved)
        {
            report.Status = LostReportStatus.Resolved;
            await context.SaveChangesAsync();
            TempData["Success"] = "Lost report marked as Resolved.";
        }

        return RedirectToAction(nameof(Details), new { id = report.Id });
    }

    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var report = await context.LostReports
            .AsNoTracking()
            .Include(l => l.Category)
            .Include(l => l.Location)
            .Include(l => l.Images)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (report == null)
        {
            return NotFound();
        }

        var currentUserId = userManager.GetUserId(User);
        if (report.UserId != currentUserId)
        {
            return Forbid();
        }

        return View(report);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var report = await context.LostReports
            .Include(l => l.Images)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (report == null)
        {
            return NotFound();
        }

        var currentUserId = userManager.GetUserId(User);
        if (report.UserId != currentUserId)
        {
            return Forbid();
        }

        var filePaths = report.Images.Select(i => i.FilePath).ToList();

        context.LostReports.Remove(report);
        await context.SaveChangesAsync();

        imageService.DeleteFiles(filePaths);

        TempData["Success"] = "Lost report deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDropdownsAsync(int? selectedCategoryId = null, int? selectedLocationId = null)
    {
        var categories = await context.Categories.AsNoTracking().OrderBy(c => c.Id).ToListAsync();
        var locations = await context.Locations.AsNoTracking().OrderBy(l => l.Id).ToListAsync();

        ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedCategoryId);
        ViewBag.Locations = new SelectList(locations, "Id", "Name", selectedLocationId);
    }
}
