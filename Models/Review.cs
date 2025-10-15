using System;
using System.ComponentModel.DataAnnotations;

namespace RoomBuddy.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required]
        public string ReviewerId { get; set; } = string.Empty;

        [Required]
        public string ReviewedUserId { get; set; } = string.Empty;

        public int? ListingId { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        [StringLength(2000)]
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ApplicationUser? Reviewer { get; set; }
        public ApplicationUser? ReviewedUser { get; set; }
        public RoomListing? Listing { get; set; }
    }
}
