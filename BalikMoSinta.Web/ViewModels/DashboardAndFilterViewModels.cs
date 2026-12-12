using BalikMoSinta.Web.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BalikMoSinta.Web.ViewModels;

public class FoundItemFilterViewModel
{
    public string? Keyword { get; set; }
    public int? CategoryId { get; set; }
    public int? LocationId { get; set; }

    public SelectList? Categories { get; set; }
    public SelectList? Locations { get; set; }
    public List<FoundItem> Items { get; set; } = new();
}

public class MyPostsViewModel
{
    public List<FoundItem> FoundItems { get; set; } = new();
    public List<LostReport> LostReports { get; set; } = new();
}

public class DashboardViewModel
{
    public int LostCount { get; set; }
    public int FoundCount { get; set; }
    public int ReturnedCount { get; set; }
    public List<FoundItem> RecentFoundItems { get; set; } = new();
}
