using System.ComponentModel.DataAnnotations;

namespace BalikMoSinta.Web.Models;

/// <summary>
/// Represents a lost item report submitted by a user.
/// </summary>
public class LostReport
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
    [NotInFutureDate(ErrorMessage = "Date lost cannot be in the future.")]
    [Display(Name = "Date Lost")]
    public DateTime DateLost { get; set; } = DateTime.Today;

    public LostReportStatus Status { get; set; } = LostReportStatus.Open;

    public ApplicationUser? User { get; set; }
    public Category? Category { get; set; }
    public Location? Location { get; set; }
    public ICollection<ItemImage> Images { get; set; } = new List<ItemImage>();
    public ICollection<LostReportComment> Comments { get; set; } = new List<LostReportComment>();
}
