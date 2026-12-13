using System.ComponentModel.DataAnnotations;

namespace BalikMoSinta.Web.Models;

public class LostReportComment
{
    public int Id { get; set; }

    [Required]
    public int LostReportId { get; set; }

    public string? UserId { get; set; }

    [Required]
    [StringLength(100)]
    public string DisplayName { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string Content { get; set; } = string.Empty;

    public DateTime DateCreated { get; set; } = DateTime.Now;

    public DateTime? DateEdited { get; set; }

    public LostReport? LostReport { get; set; }

    public ApplicationUser? User { get; set; }
}
