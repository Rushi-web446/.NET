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
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public async Task<IActionResult> Dashboard()
        {
            ViewData["UsersCount"] = await _db.Users.CountAsync();
            ViewData["ListingsCount"] = await _db.RoomListings.CountAsync();
            ViewData["RequestsCount"] = await _db.Requests.CountAsync();
            var flags = await _db.Flags.OrderByDescending(f => f.CreatedAt).ToListAsync();
            return View(flags);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResolveFlag(int id, string? resolution)
        {
            var flag = await _db.Flags.FindAsync(id);
            if (flag == null) return NotFound();
            var admin = await _userManager.GetUserAsync(User);
            flag.Resolved = true;
            flag.ResolvedByAdminId = admin?.Id;
            flag.ResolutionComment = resolution;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Dashboard));
        }
    }
}


