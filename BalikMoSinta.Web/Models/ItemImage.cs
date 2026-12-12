using System.ComponentModel.DataAnnotations;

namespace BalikMoSinta.Web.Models;

/// <summary>
/// Represents an uploaded image belonging to either a FoundItem or a LostReport.
/// </summary>
public class ItemImage
{
    public int Id { get; set; }

    public int? LostReportId { get; set; }
    public int? FoundItemId { get; set; }

    [Required]
    [StringLength(260)]
    public string FilePath { get; set; } = string.Empty;

    public FoundItem? FoundItem { get; set; }
    public LostReport? LostReport { get; set; }
}
