using ANDtr.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ANDtr.Data;

// IdentityDbContext<AppUser> = a normal DbContext plus the Identity tables
// (AspNetUsers, AspNetRoles, AspNetUserRoles, ...)
public class DatabaseContext : IdentityDbContext<AppUser>
{
    // The options (which database, connection string) are passed in from Program.cs
    public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
    {
    }

    // Each DbSet becomes a table in the database
    public DbSet<Product> Products { get; set; }
}
