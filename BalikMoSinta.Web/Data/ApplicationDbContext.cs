using BalikMoSinta.Web.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BalikMoSinta.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<FoundItem> FoundItems => Set<FoundItem>();
    public DbSet<LostReport> LostReports => Set<LostReport>();
    public DbSet<LostReportComment> LostReportComments => Set<LostReportComment>();
    public DbSet<Claim> Claims => Set<Claim>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<ItemImage> ItemImages => Set<ItemImage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<FoundItem>(entity =>
        {
            entity.HasOne(f => f.User)
                .WithMany(u => u.FoundItems)
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(f => f.Category)
                .WithMany()
                .HasForeignKey(f => f.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(f => f.Location)
                .WithMany()
                .HasForeignKey(f => f.LocationId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<LostReport>(entity =>
        {
            entity.HasOne(l => l.User)
                .WithMany(u => u.LostReports)
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(l => l.Category)
                .WithMany()
                .HasForeignKey(l => l.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(l => l.Location)
                .WithMany()
                .HasForeignKey(l => l.LocationId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<LostReportComment>(entity =>
        {
            entity.HasOne(c => c.LostReport)
                .WithMany(l => l.Comments)
                .HasForeignKey(c => c.LostReportId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(c => c.User)
                .WithMany(u => u.LostReportComments)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Claim>(entity =>
        {
            entity.HasOne(c => c.FoundItem)
                .WithMany(f => f.Claims)
                .HasForeignKey(c => c.FoundItemId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(c => c.ClaimantUser)
                .WithMany(u => u.Claims)
                .HasForeignKey(c => c.ClaimantUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Notification>(entity =>
        {
            entity.HasOne(n => n.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(n => n.FoundItem)
                .WithMany()
                .HasForeignKey(n => n.FoundItemId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<ItemImage>(entity =>
        {
            entity.ToTable(t => t.HasCheckConstraint(
                "CK_ItemImage_SingleParent",
                "([LostReportId] IS NOT NULL AND [FoundItemId] IS NULL) OR ([LostReportId] IS NULL AND [FoundItemId] IS NOT NULL)"));

            entity.HasOne(i => i.FoundItem)
                .WithMany(f => f.Images)
                .HasForeignKey(i => i.FoundItemId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(i => i.LostReport)
                .WithMany(l => l.Images)
                .HasForeignKey(i => i.LostReportId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Electronics" },
            new Category { Id = 2, Name = "IDs" },
            new Category { Id = 3, Name = "Bags" },
            new Category { Id = 4, Name = "Clothing" },
            new Category { Id = 5, Name = "Keys" },
            new Category { Id = 6, Name = "Books" },
            new Category { Id = 7, Name = "Others" }
        );

        builder.Entity<Location>().HasData(
            new Location { Id = 1, Name = "Library", Description = "Ninoy Aquino Library and Learning Resources Center" },
            new Location { Id = 2, Name = "Canteen", Description = "PUP Lagoon and Campus Food Court Areas" },
            new Location { Id = 3, Name = "Gym", Description = "PUP Gymnasium and Sports Complex" },
            new Location { Id = 4, Name = "Main Building", Description = "PUP Mabini Campus Main Academic Building" },
            new Location { Id = 5, Name = "Chapel", Description = "PUP Interfaith Chapel and Quiet Grounds" },
            new Location { Id = 6, Name = "Others", Description = "Other PUP Campus Buildings or Outdoor Areas" }
        );
    }
}
