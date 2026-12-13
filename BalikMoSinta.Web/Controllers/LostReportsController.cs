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
        var vm = await BuildDetailsViewModelAsync(id);
        return vm == null ? NotFound() : View(vm);
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(
        int id,
        [Bind(Prefix = "NewComment")] LostReportCommentFormViewModel model)
    {
        var report = await context.LostReports
            .AsNoTracking()
            .Where(l => l.Id == id)
            .Select(l => new { l.Id, l.Status })
            .FirstOrDefaultAsync();

        if (report == null)
        {
            return NotFound();
        }

        if (report.Status == LostReportStatus.Resolved)
        {
            TempData["Error"] = "Comments are closed for resolved lost reports.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var isAuthenticated = User.Identity?.IsAuthenticated == true;
        var currentUser = isAuthenticated ? await userManager.GetUserAsync(User) : null;
        if (isAuthenticated && currentUser == null)
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            var details = await BuildDetailsViewModelAsync(id);
            if (details == null)
            {
                return NotFound();
            }

            details.NewComment = model;
            return View("Details", details);
        }

        context.LostReportComments.Add(new LostReportComment
        {
            LostReportId = id,
            UserId = currentUser?.Id,
            DisplayName = currentUser?.FullName ?? "Anonymous",
            Content = model.Content.Trim(),
            DateCreated = DateTime.Now
        });

        await context.SaveChangesAsync();
        TempData["Success"] = "Your comment was posted.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize]
    public async Task<IActionResult> EditComment(int id)
    {
        var comment = await context.LostReportComments
            .Include(c => c.LostReport)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (comment == null)
        {
            return NotFound();
        }

        if (comment.UserId == null || comment.UserId != userManager.GetUserId(User))
        {
            return Forbid();
        }

        return View(new LostReportCommentEditViewModel
        {
            Id = comment.Id,
            LostReportId = comment.LostReportId,
            ReportTitle = comment.LostReport?.Title ?? "Lost report",
            Content = comment.Content
        });
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditComment(int id, LostReportCommentEditViewModel model)
    {
        var comment = await context.LostReportComments
            .Include(c => c.LostReport)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (comment == null)
        {
            return NotFound();
        }

        if (comment.UserId == null || comment.UserId != userManager.GetUserId(User))
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            model.Id = comment.Id;
            model.LostReportId = comment.LostReportId;
            model.ReportTitle = comment.LostReport?.Title ?? "Lost report";
            return View(model);
        }

        comment.Content = model.Content.Trim();
        comment.DateEdited = DateTime.Now;
        await context.SaveChangesAsync();

        TempData["Success"] = "Your comment was updated.";
        return RedirectToAction(nameof(Details), new { id = comment.LostReportId });
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteComment(int id)
    {
        var comment = await context.LostReportComments
            .Include(c => c.LostReport)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (comment == null)
        {
            return NotFound();
        }

        if (comment.LostReport?.UserId != userManager.GetUserId(User))
        {
            return Forbid();
        }

        var reportId = comment.LostReportId;
        context.LostReportComments.Remove(comment);
        await context.SaveChangesAsync();

        TempData["Success"] = "The comment was deleted.";
        return RedirectToAction(nameof(Details), new { id = reportId });
    }

    private async Task<LostReportDetailsViewModel?> BuildDetailsViewModelAsync(int id)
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
            return null;
        }

        var currentUserId = userManager.GetUserId(User);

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

        var comments = await context.LostReportComments
            .AsNoTracking()
            .Where(c => c.LostReportId == id)
            .OrderByDescending(c => c.DateCreated)
            .ThenByDescending(c => c.Id)
            .ToListAsync();

        return new LostReportDetailsViewModel
        {
            Report = report,
            IsOwner = currentUserId != null && report.UserId == currentUserId,
            IsAuthenticated = User.Identity?.IsAuthenticated == true,
            CurrentUserId = currentUserId,
            ReporterName = report.User?.FullName ?? "PUP User",
            PossibleMatches = possibleMatches,
            Comments = comments
        };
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
