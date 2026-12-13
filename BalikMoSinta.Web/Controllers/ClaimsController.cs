using BalikMoSinta.Web.Data;
using BalikMoSinta.Web.Models;
using BalikMoSinta.Web.Services;
using BalikMoSinta.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BalikMoSinta.Web.Controllers;

[Authorize]
public class ClaimsController(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager,
    NotificationService notificationService) : Controller
{
    public async Task<IActionResult> Create(int foundItemId)
    {
        var item = await context.FoundItems
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.Id == foundItemId);

        if (item == null)
        {
            return NotFound();
        }

        var currentUserId = userManager.GetUserId(User)!;
        if (item.UserId == currentUserId)
        {
            TempData["Error"] = "You cannot claim your own found item.";
            return RedirectToAction("Details", "FoundItems", new { id = foundItemId });
        }

        if (item.Status == FoundItemStatus.Returned)
        {
            TempData["Error"] = "This item has already been returned.";
            return RedirectToAction("Details", "FoundItems", new { id = foundItemId });
        }

        var hasPendingClaim = await context.Claims.AnyAsync(c =>
            c.FoundItemId == foundItemId &&
            c.ClaimantUserId == currentUserId &&
            c.Status == ClaimStatus.Pending);

        if (hasPendingClaim)
        {
            TempData["Error"] = "You already have a pending claim for this item.";
            return RedirectToAction("Details", "FoundItems", new { id = foundItemId });
        }

        return View(new ClaimFormViewModel
        {
            FoundItemId = item.Id,
            FoundItemTitle = item.Title
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ClaimFormViewModel model)
    {
        var item = await context.FoundItems.FirstOrDefaultAsync(f => f.Id == model.FoundItemId);
        if (item == null)
        {
            return NotFound();
        }

        var currentUserId = userManager.GetUserId(User)!;
        if (item.UserId == currentUserId)
        {
            TempData["Error"] = "You cannot claim your own found item.";
            return RedirectToAction("Details", "FoundItems", new { id = item.Id });
        }

        if (item.Status == FoundItemStatus.Returned)
        {
            TempData["Error"] = "This item has already been returned.";
            return RedirectToAction("Details", "FoundItems", new { id = item.Id });
        }

        var hasPendingClaim = await context.Claims.AnyAsync(c =>
            c.FoundItemId == item.Id &&
            c.ClaimantUserId == currentUserId &&
            c.Status == ClaimStatus.Pending);

        if (hasPendingClaim)
        {
            TempData["Error"] = "You already have a pending claim for this item.";
            return RedirectToAction("Details", "FoundItems", new { id = item.Id });
        }

        if (!ModelState.IsValid)
        {
            model.FoundItemTitle = item.Title;
            return View(model);
        }

        var claim = new Claim
        {
            FoundItemId = item.Id,
            ClaimantUserId = currentUserId,
            ProofDescription = model.ProofDescription.Trim(),
            DateSubmitted = DateTime.Now,
            Status = ClaimStatus.Pending
        };

        context.Claims.Add(claim);
        item.Status = FoundItemStatus.ClaimPending;
        notificationService.Queue(
            item.UserId,
            $"New claim submitted for your found item \"{item.Title}\".",
            NotificationTargetType.ReviewClaims,
            item.Id);

        await context.SaveChangesAsync();

        TempData["Success"] = "Your claim has been submitted.";
        return RedirectToAction("Details", "FoundItems", new { id = item.Id });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var claim = await context.Claims
            .Include(c => c.FoundItem)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (claim == null)
        {
            return NotFound();
        }

        var currentUserId = userManager.GetUserId(User)!;
        if (claim.ClaimantUserId != currentUserId)
        {
            return Forbid();
        }

        if (claim.Status != ClaimStatus.Pending)
        {
            TempData["Error"] = "Only pending claims can be edited.";
            return RedirectToAction("Details", "FoundItems", new { id = claim.FoundItemId });
        }

        return View(new ClaimFormViewModel
        {
            Id = claim.Id,
            FoundItemId = claim.FoundItemId,
            FoundItemTitle = claim.FoundItem?.Title ?? "Found Item",
            ProofDescription = claim.ProofDescription
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ClaimFormViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        var claim = await context.Claims
            .Include(c => c.FoundItem)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (claim == null)
        {
            return NotFound();
        }

        var currentUserId = userManager.GetUserId(User)!;
        if (claim.ClaimantUserId != currentUserId)
        {
            return Forbid();
        }

        if (claim.Status != ClaimStatus.Pending)
        {
            TempData["Error"] = "Only pending claims can be edited.";
            return RedirectToAction("Details", "FoundItems", new { id = claim.FoundItemId });
        }

        if (!ModelState.IsValid)
        {
            model.FoundItemTitle = claim.FoundItem?.Title ?? "Found Item";
            return View(model);
        }

        claim.ProofDescription = model.ProofDescription.Trim();
        await context.SaveChangesAsync();

        TempData["Success"] = "Your claim was updated.";
        return RedirectToAction("Details", "FoundItems", new { id = claim.FoundItemId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Withdraw(int id)
    {
        var claim = await context.Claims
            .Include(c => c.FoundItem)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (claim == null)
        {
            return NotFound();
        }

        var currentUserId = userManager.GetUserId(User)!;
        if (claim.ClaimantUserId != currentUserId)
        {
            return Forbid();
        }

        if (claim.Status != ClaimStatus.Pending)
        {
            TempData["Error"] = "Only pending claims can be withdrawn.";
            return RedirectToAction("Details", "FoundItems", new { id = claim.FoundItemId });
        }

        var foundItem = claim.FoundItem!;
        context.Claims.Remove(claim);

        var otherPendingExists = await context.Claims.AnyAsync(c =>
            c.FoundItemId == foundItem.Id &&
            c.Id != claim.Id &&
            c.Status == ClaimStatus.Pending);

        if (!otherPendingExists && foundItem.Status == FoundItemStatus.ClaimPending)
        {
            foundItem.Status = FoundItemStatus.Available;
        }

        await context.SaveChangesAsync();

        TempData["Success"] = "Your pending claim was withdrawn.";
        return RedirectToAction("Details", "FoundItems", new { id = foundItem.Id });
    }

    public async Task<IActionResult> Review(int foundItemId)
    {
        var item = await context.FoundItems
            .AsNoTracking()
            .Include(f => f.Category)
            .Include(f => f.Location)
            .Include(f => f.Claims)
                .ThenInclude(c => c.ClaimantUser)
            .FirstOrDefaultAsync(f => f.Id == foundItemId);

        if (item == null)
        {
            return NotFound();
        }

        var currentUserId = userManager.GetUserId(User)!;
        if (item.UserId != currentUserId)
        {
            return Forbid();
        }

        var vm = new ClaimReviewPageViewModel
        {
            FoundItem = item,
            Claims = item.Claims
                .OrderBy(c => c.Status)
                .ThenByDescending(c => c.DateSubmitted)
                .Select(c => new ClaimReviewItemViewModel
                {
                    ClaimId = c.Id,
                    ClaimantName = c.ClaimantUser?.FullName ?? "PUP User",
                    ClaimantEmail = c.Status == ClaimStatus.Approved ? c.ClaimantUser?.Email : null,
                    ClaimantContactNumber = c.Status == ClaimStatus.Approved ? c.ClaimantUser?.ContactNumber : null,
                    ProofDescription = c.ProofDescription,
                    DateSubmitted = c.DateSubmitted,
                    Status = c.Status
                })
                .ToList()
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var claim = await context.Claims
            .Include(c => c.FoundItem)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (claim == null || claim.FoundItem == null)
        {
            return NotFound();
        }

        var currentUserId = userManager.GetUserId(User)!;
        if (claim.FoundItem.UserId != currentUserId)
        {
            return Forbid();
        }

        if (claim.Status != ClaimStatus.Pending || claim.FoundItem.Status == FoundItemStatus.Returned)
        {
            TempData["Error"] = "This claim cannot be approved.";
            return RedirectToAction(nameof(Review), new { foundItemId = claim.FoundItemId });
        }

        claim.Status = ClaimStatus.Approved;
        claim.FoundItem.Status = FoundItemStatus.Returned;
        notificationService.Queue(
            claim.ClaimantUserId,
            $"Your claim for \"{claim.FoundItem.Title}\" was approved! View the item details for storage location and finder contact info.",
            NotificationTargetType.FoundItemDetails,
            claim.FoundItemId);

        var otherPendingClaims = await context.Claims
            .Where(c => c.FoundItemId == claim.FoundItemId && c.Id != claim.Id && c.Status == ClaimStatus.Pending)
            .ToListAsync();

        foreach (var other in otherPendingClaims)
        {
            other.Status = ClaimStatus.Rejected;
            notificationService.Queue(
                other.ClaimantUserId,
                $"Your claim for \"{claim.FoundItem.Title}\" was rejected because another claim was approved.",
                NotificationTargetType.FoundItemDetails,
                claim.FoundItemId);
        }

        await context.SaveChangesAsync();

        TempData["Success"] = "Claim approved and item marked as Returned.";
        return RedirectToAction(nameof(Review), new { foundItemId = claim.FoundItemId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id)
    {
        var claim = await context.Claims
            .Include(c => c.FoundItem)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (claim == null || claim.FoundItem == null)
        {
            return NotFound();
        }

        var currentUserId = userManager.GetUserId(User)!;
        if (claim.FoundItem.UserId != currentUserId)
        {
            return Forbid();
        }

        if (claim.Status != ClaimStatus.Pending)
        {
            TempData["Error"] = "Only pending claims can be rejected.";
            return RedirectToAction(nameof(Review), new { foundItemId = claim.FoundItemId });
        }

        claim.Status = ClaimStatus.Rejected;
        notificationService.Queue(
            claim.ClaimantUserId,
            $"Your claim for \"{claim.FoundItem.Title}\" was rejected by the finder.",
            NotificationTargetType.FoundItemDetails,
            claim.FoundItemId);

        var otherPendingExists = await context.Claims.AnyAsync(c =>
            c.FoundItemId == claim.FoundItemId &&
            c.Id != claim.Id &&
            c.Status == ClaimStatus.Pending);

        if (!otherPendingExists && claim.FoundItem.Status == FoundItemStatus.ClaimPending)
        {
            claim.FoundItem.Status = FoundItemStatus.Available;
        }

        await context.SaveChangesAsync();

        TempData["Success"] = "Claim rejected.";
        return RedirectToAction(nameof(Review), new { foundItemId = claim.FoundItemId });
    }
}
