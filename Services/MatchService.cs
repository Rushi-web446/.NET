using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RoomBuddy.Data;

namespace RoomBuddy.Services
{
    public class MatchService : IMatchService
    {
        private readonly ApplicationDbContext _db;

        public MatchService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<int> ComputeCompatibilityAsync(string seekerId, int listingId)
        {
            var seeker = await _db.Users.FindAsync(seekerId);
            var listing = await _db.RoomListings.FindAsync(listingId);
            if (seeker == null || listing == null)
            {
                return 0;
            }

            int score = 0;

            if (!string.IsNullOrWhiteSpace(seeker.City) &&
                string.Equals(seeker.City, listing.City, StringComparison.OrdinalIgnoreCase))
            {
                score += 30;
            }

            var provider = await _db.Users.FindAsync(listing.ProviderId);
            if (provider != null)
            {
                if (!seeker.Smoking && provider.Smoking == false)
                {
                    score += 20;
                }

                if (!string.IsNullOrWhiteSpace(seeker.FoodPreference) &&
                    string.Equals(seeker.FoodPreference, provider.FoodPreference, StringComparison.OrdinalIgnoreCase))
                {
                    score += 20;
                }

                if (!string.IsNullOrWhiteSpace(seeker.Lifestyle) &&
                    string.Equals(seeker.Lifestyle, provider.Lifestyle, StringComparison.OrdinalIgnoreCase))
                {
                    score += 15;
                }
            }
            if(string.Equals(provider.Gender,seeker.Gender))
            {
                score += 20;
            }

            return Math.Clamp(score, 0, 100);
        }
    }
}


