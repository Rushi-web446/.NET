using System;
using System.ComponentModel.DataAnnotations;

namespace RoomBuddy.Models
{
    public enum RequestStatus
    {
        Pending = 0,
        Accepted = 1,
        Rejected = 2
    }

    public class Request
    {
        public int Id { get; set; }

        [Required]
        public int RoomListingId { get; set; }

        [Required]
        public string SeekerId { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Message { get; set; }

        public RequestStatus Status { get; set; } = RequestStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? RespondedAt { get; set; }

        public RoomListing? RoomListing { get; set; }
        public ApplicationUser? Seeker { get; set; }
    }
}
