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

public class FoundItemsController(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager,
    ImageService imageService,
    NotificationService notificationService) : Controller
{
    [AllowAnonymous]
    public async Task<IActionResult> Index(string? keyword, int? categoryId, int? locationId)
    {
        var query = context.FoundItems
            .AsNoTracking()
            .Include(f => f.Category)
            .Include(f => f.Location)
            .Include(f => f.Images)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var term = keyword.Trim();
            query = query.Where(f => f.Title.Contains(term) || f.Description.Contains(term));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(f => f.CategoryId == categoryId.Value);
        }

        if (locationId.HasValue)
        {
            query = query.Where(f => f.LocationId == locationId.Value);
        }

        var items = await query
            .OrderByDescending(f => f.DateFound)
            .ThenByDescending(f => f.Id)
            .ToListAsync();

        var categories = await context.Categories.AsNoTracking().OrderBy(c => c.Id).ToListAsync();
        var locations = await context.Locations.AsNoTracking().OrderBy(l => l.Id).ToListAsync();

        var vm = new FoundItemFilterViewModel
        {
            Keyword = keyword,
            CategoryId = categoryId,
            LocationId = locationId,
            Categories = new SelectList(categories, "Id", "Name", categoryId),
            Locations = new SelectList(locations, "Id", "Name", locationId),
            Items = items
        };

        return View(vm);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var item = await context.FoundItems
            .AsNoTracking()
            .Include(f => f.Category)
            .Include(f => f.Location)
            .Include(f => f.Images)
            .Include(f => f.User)
            .Include(f => f.Claims)
            .FirstOrDefaultAsync(f => f.Id == id);

        if (item == null)
        {
            return NotFound();
        }

        var currentUserId = userManager.GetUserId(User);
        var isOwner = currentUserId != null && item.UserId == currentUserId;
        var currentUserClaim = currentUserId == null
            ? null
            : item.Claims
                .Where(c => c.ClaimantUserId == currentUserId)
                .OrderByDescending(c => c.DateSubmitted)
                .FirstOrDefault();

        var hasApprovedClaim = currentUserId != null &&
            item.Claims.Any(c => c.ClaimantUserId == currentUserId && c.Status == ClaimStatus.Approved);

        var canViewPrivateDetails = isOwner || hasApprovedClaim;
        var hasPendingClaim = currentUserId != null &&
            item.Claims.Any(c => c.ClaimantUserId == currentUserId && c.Status == ClaimStatus.Pending);

        var vm = new FoundItemDetailsViewModel
        {
            Item = item,
            IsOwner = isOwner,
            CanViewPrivateDetails = canViewPrivateDetails,
            FinderName = item.User?.FullName ?? "PUP User",
            FinderEmail = canViewPrivateDetails ? item.User?.Email : null,
            FinderContactNumber = canViewPrivateDetails ? item.User?.ContactNumber : null,
            CurrentUserClaim = currentUserClaim,
            CanSubmitClaim = currentUserId != null
                             && !isOwner
                             && item.Status != FoundItemStatus.Returned
                             && !hasPendingClaim,
            PendingClaimsCount = isOwner ? item.Claims.Count(c => c.Status == ClaimStatus.Pending) : 0
        };

        return View(vm);
    }

    [Authorize]
    public async Task<IActionResult> Create()
    {
        await PopulateDropdownsAsync();
        return View(new FoundItemFormViewModel { DateFound = DateTime.Today });
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FoundItemFormViewModel model)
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

        var item = new FoundItem
        {
            UserId = currentUserId,
            CategoryId = model.CategoryId,
            LocationId = model.LocationId,
            Title = model.Title.Trim(),
            Description = model.Description.Trim(),
            DateFound = model.DateFound.Date,
            StorageLocation = model.StorageLocation.Trim(),
            Status = FoundItemStatus.Available,
            Images = savedPaths.Select(p => new ItemImage { FilePath = p }).ToList()
        };

        context.FoundItems.Add(item);
        await context.SaveChangesAsync();

        TempData["Success"] = "Found item posted successfully.";
        return RedirectToAction(nameof(Details), new { id = item.Id });
    }

    [Authorize]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await context.FoundItems
            .Include(f => f.Images)
            .FirstOrDefaultAsync(f => f.Id == id);

        if (item == null)
        {
            return NotFound();
        }

        var currentUserId = userManager.GetUserId(User);
        if (item.UserId != currentUserId)
        {
            return Forbid();
        }

        if (item.Status == FoundItemStatus.Returned)
        {
            TempData["Error"] = "A returned item cannot be edited.";
            return RedirectToAction(nameof(Details), new { id = item.Id });
        }

        await PopulateDropdownsAsync(item.CategoryId, item.LocationId);

        var vm = new FoundItemFormViewModel
        {
            Id = item.Id,
            Title = item.Title,
            Description = item.Description,
            CategoryId = item.CategoryId,
            LocationId = item.LocationId,
            DateFound = item.DateFound,
            StorageLocation = item.StorageLocation,
            ExistingImages = item.Images.ToList()
        };

        return View(vm);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, FoundItemFormViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        var item = await context.FoundItems
            .Include(f => f.Images)
            .FirstOrDefaultAsync(f => f.Id == id);

        if (item == null)
        {
            return NotFound();
        }

        var currentUserId = userManager.GetUserId(User);
        if (item.UserId != currentUserId)
        {
            return Forbid();
        }

        if (item.Status == FoundItemStatus.Returned)
        {
            TempData["Error"] = "A returned item cannot be edited.";
            return RedirectToAction(nameof(Details), new { id = item.Id });
        }

        var imagesToRemove = item.Images
            .Where(img => model.RemoveImageIds.Contains(img.Id))
            .ToList();
        var remainingCount = item.Images.Count - imagesToRemove.Count;

        var (savedPaths, imageError) = await imageService.SaveImagesAsync(model.Photos, remainingCount);
        if (imageError != null)
        {
            ModelState.AddModelError(nameof(model.Photos), imageError);
        }

        if (!ModelState.IsValid)
        {
            imageService.DeleteFiles(savedPaths);
            model.ExistingImages = item.Images.ToList();
            await PopulateDropdownsAsync(model.CategoryId, model.LocationId);
            return View(model);
        }

        item.Title = model.Title.Trim();
        item.Description = model.Description.Trim();
        item.CategoryId = model.CategoryId;
        item.LocationId = model.LocationId;
        item.DateFound = model.DateFound.Date;
        item.StorageLocation = model.StorageLocation.Trim();

        if (imagesToRemove.Count > 0)
        {
            imageService.DeleteFiles(imagesToRemove.Select(i => i.FilePath));
            context.ItemImages.RemoveRange(imagesToRemove);
        }

        foreach (var path in savedPaths)
        {
            item.Images.Add(new ItemImage { FilePath = path });
        }

        await context.SaveChangesAsync();

        TempData["Success"] = "Found item updated successfully.";
        return RedirectToAction(nameof(Details), new { id = item.Id });
    }

    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await context.FoundItems
            .AsNoTracking()
            .Include(f => f.Category)
            .Include(f => f.Location)
            .Include(f => f.Images)
            .FirstOrDefaultAsync(f => f.Id == id);

        if (item == null)
        {
            return NotFound();
        }

        var currentUserId = userManager.GetUserId(User);
        if (item.UserId != currentUserId)
        {
            return Forbid();
        }

        if (item.Status == FoundItemStatus.Returned)
        {
            TempData["Error"] = "A returned item cannot be deleted.";
            return RedirectToAction(nameof(Details), new { id = item.Id });
        }

        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await context.FoundItems
            .Include(f => f.Images)
            .Include(f => f.Claims)
            .FirstOrDefaultAsync(f => f.Id == id);

        if (item == null)
        {
            return NotFound();
        }

        var currentUserId = userManager.GetUserId(User);
        if (item.UserId != currentUserId)
        {
            return Forbid();
        }

        if (item.Status == FoundItemStatus.Returned)
        {
            TempData["Error"] = "A returned item cannot be deleted.";
            return RedirectToAction(nameof(Details), new { id = item.Id });
        }

        var pendingClaimants = item.Claims
            .Where(c => c.Status == ClaimStatus.Pending)
            .Select(c => c.ClaimantUserId)
            .Distinct()
            .ToList();

        foreach (var claimantId in pendingClaimants)
        {
            notificationService.Queue(
                claimantId,
                $"The found item \"{item.Title}\" you claimed was deleted by the finder.");
        }

        var filePaths = item.Images.Select(i => i.FilePath).ToList();

        context.FoundItems.Remove(item);
        await context.SaveChangesAsync();

        imageService.DeleteFiles(filePaths);

        TempData["Success"] = "Found item deleted successfully.";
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
