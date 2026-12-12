using System.ComponentModel.DataAnnotations;

namespace BalikMoSinta.Web.Models;

/// <summary>
/// Represents an item found on campus and reported by a user.
/// </summary>
public class FoundItem
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    [Required]
    [Display(Name = "Location")]
    public int LocationId { get; set; }

    [Required]
    [StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    [NotInFutureDate(ErrorMessage = "Date found cannot be in the future.")]
    [Display(Name = "Date Found")]
    public DateTime DateFound { get; set; } = DateTime.Today;

    public FoundItemStatus Status { get; set; } = FoundItemStatus.Available;

    [Required]
    [StringLength(200)]
    [Display(Name = "Storage Location")]
    public string StorageLocation { get; set; } = string.Empty;

    public ApplicationUser? User { get; set; }
    public Category? Category { get; set; }
    public Location? Location { get; set; }
    public ICollection<ItemImage> Images { get; set; } = new List<ItemImage>();
    public ICollection<Claim> Claims { get; set; } = new List<Claim>();
}
