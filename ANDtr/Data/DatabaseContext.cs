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
    public DbSet<RiskReview> RiskReviews { get; set; }
    public DbSet<ReviewNotice> ReviewNotices { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public DbSet<ReviewShare> ReviewShares { get; set; }

    // Rules EF Core can't work out from the classes alone: lengths, unique pairs, and what happens on delete
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);   // sets up the Identity tables - must come first

        builder.Entity<RiskReview>(review =>
        {
            review.Property(r => r.Title).HasMaxLength(120);
            review.Property(r => r.Description).HasMaxLength(1000);

            // Deleting an account must not silently delete the reviews it made
            review.HasOne(r => r.CreatedBy).WithMany()
                .HasForeignKey(r => r.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ReviewNotice>(link =>
        {
            // The same notice can't be added to the same review twice
            link.HasIndex(n => new { n.RiskReviewId, n.ProductId }).IsUnique();

            // Deleting a review removes its notice links (and, below, their comments)
            link.HasOne(n => n.RiskReview).WithMany(r => r.Notices)
                .HasForeignKey(n => n.RiskReviewId)
                .OnDelete(DeleteBehavior.Cascade);

            link.HasOne(n => n.Product).WithMany()
                .HasForeignKey(n => n.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Comment>(comment =>
        {
            comment.Property(c => c.Text).HasMaxLength(Comment.MaxLength);

            comment.HasOne(c => c.ReviewNotice).WithMany(n => n.Comments)
                .HasForeignKey(c => c.ReviewNoticeId)
                .OnDelete(DeleteBehavior.Cascade);

            comment.HasOne(c => c.Author).WithMany()
                .HasForeignKey(c => c.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ReviewShare>(share =>
        {
            // A review is shared with each customer at most once
            share.HasIndex(s => new { s.RiskReviewId, s.CustomerId }).IsUnique();

            share.HasOne(s => s.RiskReview).WithMany(r => r.Shares)
                .HasForeignKey(s => s.RiskReviewId)
                .OnDelete(DeleteBehavior.Cascade);

            share.HasOne(s => s.Customer).WithMany()
                .HasForeignKey(s => s.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);   // customer account deleted -> their access goes too
        });
    }
}
