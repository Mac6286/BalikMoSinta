using System.ComponentModel.DataAnnotations;
using BalikMoSinta.Web.Models;

namespace BalikMoSinta.Web.ViewModels;

public class ClaimFormViewModel
{
    public int Id { get; set; }
    public int FoundItemId { get; set; }
    public string FoundItemTitle { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    [Display(Name = "Proof Description")]
    public string ProofDescription { get; set; } = string.Empty;
}

public class ClaimReviewItemViewModel
{
    public int ClaimId { get; set; }
    public string ClaimantName { get; set; } = string.Empty;
    public string? ClaimantEmail { get; set; }
    public string? ClaimantContactNumber { get; set; }
    public string ProofDescription { get; set; } = string.Empty;
    public DateTime DateSubmitted { get; set; }
    public ClaimStatus Status { get; set; }
}

public class ClaimReviewPageViewModel
{
    public FoundItem FoundItem { get; set; } = null!;
    public List<ClaimReviewItemViewModel> Claims { get; set; } = new();
}
