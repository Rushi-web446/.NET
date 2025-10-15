using System;
using System.ComponentModel.DataAnnotations;

namespace RoomBuddy.Models
{
    public class Flag
    {
        public int Id { get; set; }

        [Required]
        public int ListingId { get; set; }

        [Required]
        public string ReporterId { get; set; } = string.Empty;

        [StringLength(500)]
        public string Reason { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool Resolved { get; set; } = false;

        public string? ResolvedByAdminId { get; set; }
        public string? ResolutionComment { get; set; }

        // Navigation properties
        public RoomListing? Listing { get; set; }
        public ApplicationUser? Reporter { get; set; }
        public ApplicationUser? ResolvedByAdmin { get; set; }
    }
}
