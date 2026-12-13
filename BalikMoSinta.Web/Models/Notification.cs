using System.ComponentModel.DataAnnotations;

namespace BalikMoSinta.Web.Models;

/// <summary>
/// Represents an in-app notification for a user.
/// </summary>
public class Notification
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string Message { get; set; } = string.Empty;

    public bool IsRead { get; set; }

    public DateTime DateCreated { get; set; } = DateTime.Now;

    public NotificationTargetType? TargetType { get; set; }

    public int? FoundItemId { get; set; }

    public ApplicationUser? User { get; set; }
    public FoundItem? FoundItem { get; set; }
}
