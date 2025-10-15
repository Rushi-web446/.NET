using System.ComponentModel.DataAnnotations;

namespace RoomBuddy.Models
{
    public class Favorite
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public int RoomListingId { get; set; }

        public ApplicationUser? User { get; set; }
        public RoomListing? RoomListing { get; set; }
    }
}


