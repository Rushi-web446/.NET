using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RoomBuddy.Models;

namespace RoomBuddy.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole, string>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<RoomListing> RoomListings { get; set; }
        public DbSet<Request> Requests { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Flag> Flags { get; set; }
        public DbSet<Favorite> Favorites { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<RoomListing>()
                .Property(p => p.Rent)
                .HasPrecision(10, 2);

            builder.Entity<RoomListing>()
                .HasOne(r => r.Provider)
                .WithMany()
                .HasForeignKey(r => r.ProviderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Request>()
                .HasOne(r => r.RoomListing)
                .WithMany(rl => rl.Requests)
                .HasForeignKey(r => r.RoomListingId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Request>()
                .HasOne(r => r.Seeker)
                .WithMany()
                .HasForeignKey(r => r.SeekerId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Favorite>()
                .HasIndex(f => new { f.UserId, f.RoomListingId })
                .IsUnique();

            builder.Entity<Review>()
                .HasOne(r => r.Reviewer)
                .WithMany()
                .HasForeignKey(r => r.ReviewerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Review>()
                .HasOne(r => r.ReviewedUser)
                .WithMany()
                .HasForeignKey(r => r.ReviewedUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Review>()
                .HasOne(r => r.Listing)
                .WithMany(rl => rl.Reviews)
                .HasForeignKey(r => r.ListingId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany()
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Flag>()
                .HasOne(f => f.Listing)
                .WithMany(rl => rl.Flags)
                .HasForeignKey(f => f.ListingId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Flag>()
                .HasOne(f => f.Reporter)
                .WithMany()
                .HasForeignKey(f => f.ReporterId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Flag>()
                .HasOne(f => f.ResolvedByAdmin)
                .WithMany()
                .HasForeignKey(f => f.ResolvedByAdminId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<Favorite>()
                .HasOne(f => f.User)
                .WithMany()
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Favorite>()
                .HasOne(f => f.RoomListing)
                .WithMany(rl => rl.Favorites)
                .HasForeignKey(f => f.RoomListingId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<RoomListing>()
                .HasIndex(r => r.City);

            builder.Entity<RoomListing>()
                .HasIndex(r => r.AvailableFrom);

            builder.Entity<Request>()
                .HasIndex(r => r.Status);

            builder.Entity<Notification>()
                .HasIndex(n => new { n.UserId, n.IsRead });
        }
    }
}
