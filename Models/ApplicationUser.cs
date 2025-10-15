using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace RoomBuddy.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Range(16, 120)]
        public int? Age { get; set; }

        [StringLength(20)]
        public string? Gender { get; set; }

        public bool Smoking { get; set; }

        public bool Drinking { get; set; }

        [StringLength(50)]
        public string? FoodPreference { get; set; }

        [StringLength(80)]
        public string? City { get; set; }

        [StringLength(100)]
        public string? Lifestyle { get; set; }
    }
}


