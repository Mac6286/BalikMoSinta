using System.ComponentModel.DataAnnotations;

namespace BalikMoSinta.Web.Models;

/// <summary>
/// Represents a user's claim on a found item.
/// </summary>
public class Claim
{
    public int Id { get; set; }

    [Required]
    public int FoundItemId { get; set; }

    [Required]
    public string ClaimantUserId { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    [Display(Name = "Proof Description")]
    public string ProofDescription { get; set; } = string.Empty;

    public DateTime DateSubmitted { get; set; } = DateTime.Now;

    public ClaimStatus Status { get; set; } = ClaimStatus.Pending;

    public FoundItem? FoundItem { get; set; }
    public ApplicationUser? ClaimantUser { get; set; }
}
