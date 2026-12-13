using System.ComponentModel.DataAnnotations;
using BalikMoSinta.Web.Models;

namespace BalikMoSinta.Web.ViewModels;

public class LostReportFormViewModel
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
    [Display(Name = "Location Lost")]
    public int LocationId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [NotInFutureDate(ErrorMessage = "Date lost cannot be in the future.")]
    [Display(Name = "Date Lost")]
    public DateTime DateLost { get; set; } = DateTime.Today;

    [Display(Name = "Photos (up to 5, JPG/PNG/WEBP, max 5 MB each)")]
    public List<IFormFile>? Photos { get; set; }

    public List<ItemImage> ExistingImages { get; set; } = new();

    public List<int> RemoveImageIds { get; set; } = new();
}

public class LostReportDetailsViewModel
{
    public LostReport Report { get; set; } = null!;
    public bool IsOwner { get; set; }
    public bool IsAuthenticated { get; set; }
    public string? CurrentUserId { get; set; }
    public string ReporterName { get; set; } = string.Empty;
    public List<FoundItem> PossibleMatches { get; set; } = new();
    public List<LostReportComment> Comments { get; set; } = new();
    public LostReportCommentFormViewModel NewComment { get; set; } = new();
}

public class LostReportCommentFormViewModel
{
    [Required]
    [StringLength(2000)]
    [Display(Name = "Comment")]
    public string Content { get; set; } = string.Empty;
}

public class LostReportCommentEditViewModel
{
    public int Id { get; set; }
    public int LostReportId { get; set; }
    public string ReportTitle { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    [Display(Name = "Comment")]
    public string Content { get; set; } = string.Empty;
}
