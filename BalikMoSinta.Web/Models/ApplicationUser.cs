using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace BalikMoSinta.Web.Models;

/// <summary>
/// Represents a registered PUP user in the BalikMoSinta system.
/// </summary>
public class ApplicationUser : IdentityUser
{
    [Required]
    [StringLength(100)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    [Phone]
    [Display(Name = "Contact Number")]
    public string ContactNumber { get; set; } = string.Empty;

    public ICollection<FoundItem> FoundItems { get; set; } = new List<FoundItem>();
    public ICollection<LostReport> LostReports { get; set; } = new List<LostReport>();
    public ICollection<LostReportComment> LostReportComments { get; set; } = new List<LostReportComment>();
    public ICollection<Claim> Claims { get; set; } = new List<Claim>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
