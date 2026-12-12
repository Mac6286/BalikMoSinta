using System.ComponentModel.DataAnnotations;
using BalikMoSinta.Web.Models;

namespace BalikMoSinta.Web.ViewModels;

public class FoundItemFormViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    [Required]
    [Display(Name = "Location Found")]
    public int LocationId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [NotInFutureDate(ErrorMessage = "Date found cannot be in the future.")]
    [Display(Name = "Date Found")]
    public DateTime DateFound { get; set; } = DateTime.Today;

    [Required]
    [StringLength(200)]
    [Display(Name = "Storage Location")]
    public string StorageLocation { get; set; } = string.Empty;

    [Display(Name = "Photos (up to 5, JPG/PNG/WEBP, max 5 MB each)")]
    public List<IFormFile>? Photos { get; set; }

    public List<ItemImage> ExistingImages { get; set; } = new();

    public List<int> RemoveImageIds { get; set; } = new();
}

public class FoundItemDetailsViewModel
{
    public FoundItem Item { get; set; } = null!;
    public bool IsOwner { get; set; }
    public bool CanViewPrivateDetails { get; set; }
    public string FinderName { get; set; } = string.Empty;
    public string? FinderEmail { get; set; }
    public string? FinderContactNumber { get; set; }
    public Claim? CurrentUserClaim { get; set; }
    public bool CanSubmitClaim { get; set; }
    public int PendingClaimsCount { get; set; }
}
