using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoomBuddy.Models
{
    public class RoomListing
    {
        public int Id { get; set; }

        [Required]
        [StringLength(120)]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Description { get; set; }

        [StringLength(80)]
        public string City { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Address { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Range(0, 100000)]
        public decimal Rent { get; set; }

        public DateTime AvailableFrom { get; set; } = DateTime.UtcNow.Date;

        [Range(1, 50)]
        public int TotalRooms { get; set; }

        [Range(0, 50)]
        public int VacantRooms { get; set; }

        [StringLength(20)]
        public string GenderPreference { get; set; } = "Any";

        [Required]
        public string ProviderId { get; set; } = string.Empty;

        public bool IsVerified { get; set; } = false;
        public bool Wifi { get; set; }
        public bool Furnished { get; set; }
        public bool Parking { get; set; }

        public string? ImagePaths { get; set; }

        public ApplicationUser? Provider { get; set; }
        public ICollection<Request> Requests { get; set; } = new List<Request>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Flag> Flags { get; set; } = new List<Flag>();
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    }
}
