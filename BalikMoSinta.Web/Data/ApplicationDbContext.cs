using BalikMoSinta.Web.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BalikMoSinta.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Location> Locations => Set<Location>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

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
