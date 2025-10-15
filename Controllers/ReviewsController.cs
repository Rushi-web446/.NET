using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoomBuddy.Data;
using RoomBuddy.Models;

namespace RoomBuddy.Controllers
{
    [Authorize]
    public class ReviewsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReviewsController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int listingId, string reviewedUserId, int rating, string? comment)
        {
            var me = await _userManager.GetUserAsync(User);
            if (me == null) return Forbid();

            var accepted = await _db.Requests.AnyAsync(r => r.RoomListingId == listingId && r.SeekerId == me.Id && r.Status == RequestStatus.Accepted);
            if (!accepted) return BadRequest("No accepted request found for this listing.");

            var review = new Review
            {
                ReviewerId = me.Id,
                ReviewedUserId = reviewedUserId,
                ListingId = listingId,
                Rating = rating,
                Comment = comment
            };
            _db.Reviews.Add(review);
            await _db.SaveChangesAsync();
            return RedirectToAction("Details", "RoomListings", new { id = listingId });
        }

        [AllowAnonymous]
        public async Task<IActionResult> ListingReviews(int listingId)
        {
            var reviews = await _db.Reviews.Where(r => r.ListingId == listingId).OrderByDescending(r => r.CreatedAt).ToListAsync();
            return View(reviews);
        }
    }
}


