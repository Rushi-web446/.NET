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
    public class RequestsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public RequestsController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        [Authorize(Roles = "Seeker")]
        public async Task<IActionResult> My()
        {
            var me = await _userManager.GetUserAsync(User);
            if (me == null) return Forbid();
            var mine = await _db.Requests.Where(r => r.SeekerId == me.Id)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
            return View(mine);
        }

        [Authorize(Roles = "Seeker")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateRequest(int roomListingId, string? message)
        {
            var me = await _userManager.GetUserAsync(User);
            if (me == null) return Forbid();

            var listing = await _db.RoomListings.FindAsync(roomListingId);
            if (listing == null) return NotFound();

            var req = new Request
            {
                RoomListingId = roomListingId,
                SeekerId = me.Id,
                Message = message,
                Status = RequestStatus.Pending
            };
            _db.Requests.Add(req);
            await _db.SaveChangesAsync();
            return RedirectToAction("Details", "RoomListings", new { id = roomListingId });
        }

        [Authorize(Roles = "Provider")]
        public async Task<IActionResult> ViewRequestsForProvider()
        {
            var me = await _userManager.GetUserAsync(User);
            if (me == null) return Forbid();

            var listingIds = await _db.RoomListings.Where(l => l.ProviderId == me.Id).Select(l => l.Id).ToListAsync();
            var incoming = await _db.Requests.Where(r => listingIds.Contains(r.RoomListingId))
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
            return View(incoming);
        }

        [Authorize(Roles = "Provider")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Accept(int id)
        {
            var me = await _userManager.GetUserAsync(User);
            if (me == null) return Forbid();
            var req = await _db.Requests.FindAsync(id);
            if (req == null) return NotFound();

            var listing = await _db.RoomListings.FindAsync(req.RoomListingId);
            if (listing == null || listing.ProviderId != me.Id) return Forbid();

            req.Status = RequestStatus.Accepted;
            req.RespondedAt = System.DateTime.UtcNow;

            _db.Notifications.Add(new Notification
            {
                UserId = req.SeekerId,
                Title = "Request Accepted",
                Message = $"Your request for listing #{req.RoomListingId} has been accepted.",
            });

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(ViewRequestsForProvider));
        }

        [Authorize(Roles = "Provider")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            var me = await _userManager.GetUserAsync(User);
            if (me == null) return Forbid();
            var req = await _db.Requests.FindAsync(id);
            if (req == null) return NotFound();
            var listing = await _db.RoomListings.FindAsync(req.RoomListingId);
            if (listing == null || listing.ProviderId != me.Id) return Forbid();

            req.Status = RequestStatus.Rejected;
            req.RespondedAt = System.DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(ViewRequestsForProvider));
        }
    }
}


