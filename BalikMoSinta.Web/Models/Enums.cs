namespace BalikMoSinta.Web.Models;

public enum LostReportStatus
{
    Open = 0,
    Resolved = 1
}

public enum FoundItemStatus
{
    Available = 0,
    ClaimPending = 1,
    Returned = 2
}

public enum ClaimStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2
}

public enum NotificationTargetType
{
    FoundItemDetails = 0,
    ReviewClaims = 1
}
