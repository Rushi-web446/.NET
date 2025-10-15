using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoomBuddy.Data;
using RoomBuddy.Models;
using RoomBuddy.Services;

namespace RoomBuddy.Controllers
{
    public class RoomListingsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMatchService _matchService;

        public RoomListingsController(ApplicationDbContext db, UserManager<ApplicationUser> userManager, IMatchService matchService)
        {
            _db = db;
            _userManager = userManager;
            _matchService = matchService;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index(bool favOnly = false, bool providerOnly = false, int page = 1, int pageSize = 10)
        {
            var query = _db.RoomListings.AsNoTracking().OrderByDescending(r => r.Id).AsQueryable();
            List<int> myFavIds = new List<int>();
            if (User.Identity?.IsAuthenticated == true)
            {
                var me = await _userManager.GetUserAsync(User);
                if (me != null)
                {
                    myFavIds = await _db.Favorites
                        .Where(f => f.UserId == me.Id)
                        .Select(f => f.RoomListingId)
                        .ToListAsync();

                    if (favOnly)
                    {
                        query = query.Where(r => myFavIds.Contains(r.Id));
                    }
                    if (providerOnly && User.IsInRole("Provider"))
                    {
                        query = query.Where(r => r.ProviderId == me.Id);
                    }
                }
            }
            var total = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            ViewData["TotalCount"] = total;
            ViewData["Page"] = page;
            ViewData["PageSize"] = pageSize;
            ViewData["FavIds"] = myFavIds;
            ViewData["ProviderOnly"] = providerOnly;
            return View(items);
        }

        [Authorize(Roles = "Provider")]
        public async Task<IActionResult> My(int page = 1, int pageSize = 10)
        {
            var me = await _userManager.GetUserAsync(User);
            if (me == null) return Forbid();
            var query = _db.RoomListings.AsNoTracking()
                .Where(r => r.ProviderId == me.Id)
                .OrderByDescending(r => r.Id);
            var total = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            ViewData["TotalCount"] = total;
            ViewData["Page"] = page;
            ViewData["PageSize"] = pageSize;
            ViewData["FavIds"] = new List<int>();
            ViewData["ProviderOnly"] = true;
            return View("Index", items);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var listing = await _db.RoomListings.FindAsync(id);
            if (listing == null) return NotFound();

            int? score = null;
            bool isFavorite = false;
            if (User.Identity?.IsAuthenticated == true && User.IsInRole("Seeker"))
            {
                var me = await _userManager.GetUserAsync(User);
                if (me != null)
                {
                    score = await _matchService.ComputeCompatibilityAsync(me.Id, id);
                    isFavorite = await _db.Favorites.AnyAsync(f => f.UserId == me.Id && f.RoomListingId == id);
                }
            }
            ViewData["Score"] = score;
            ViewData["IsFavorite"] = isFavorite;
            return View(listing);
        }

        [Authorize(Roles = "Seeker")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleFavorite(int id, string? returnUrl)
        {
            var me = await _userManager.GetUserAsync(User);
            if (me == null) return Forbid();
            var fav = await _db.Favorites.FirstOrDefaultAsync(f => f.UserId == me.Id && f.RoomListingId == id);
            if (fav == null)
            {
                _db.Favorites.Add(new Favorite { UserId = me.Id, RoomListingId = id });
            }
            else
            {
                _db.Favorites.Remove(fav);
            }
            await _db.SaveChangesAsync();
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction(nameof(Details), new { id });
        }

        [Authorize(Roles = "Provider")]
        public IActionResult Create()
        {
            return View(new RoomListing { AvailableFrom = DateTime.UtcNow.Date });
        }

        [Authorize(Roles = "Provider")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RoomListing model)
        {
            var me = await _userManager.GetUserAsync(User);
            if (me == null) return Forbid();

            model.ProviderId = me.Id;
            ModelState.Remove(nameof(model.ProviderId)); 

            if (model.VacantRooms > model.TotalRooms)
            {
                ModelState.AddModelError(nameof(model.VacantRooms),
                    "Available rooms cannot be greater than total rooms.");
            }


            if (!ModelState.IsValid) return View(model);

            if (model.AvailableFrom == default)
            {
                model.AvailableFrom = DateTime.UtcNow.Date;
            }

            _db.RoomListings.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        [Authorize(Roles = "Provider")]
        public async Task<IActionResult> Edit(int id)
        {
            var listing = await _db.RoomListings.FindAsync(id);
            if (listing == null) return NotFound();
            var me = await _userManager.GetUserAsync(User);
            if (me == null || listing.ProviderId != me.Id) return Forbid();
            return View(listing);
        }

        [Authorize(Roles = "Provider")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RoomListing model)
        {
            ModelState.Remove(nameof(model.ProviderId));

            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            var me = await _userManager.GetUserAsync(User);
            if (me == null)
                return Forbid();

            var listing = await _db.RoomListings.FindAsync(id);
            if (listing == null)
                return NotFound();

            if (listing.ProviderId != me.Id)
                return Forbid();

            listing.Title = model.Title;
            listing.Description = model.Description;
            listing.City = model.City;
            listing.Address = model.Address;
            listing.Rent = model.Rent;
            listing.AvailableFrom = model.AvailableFrom;
            listing.TotalRooms = model.TotalRooms;
            listing.VacantRooms = model.VacantRooms;
            listing.GenderPreference = model.GenderPreference;
            listing.Wifi = model.Wifi;
            listing.Furnished = model.Furnished;
            listing.Parking = model.Parking;
            listing.ImagePaths = model.ImagePaths;


            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id = listing.Id });
        }
        [Authorize(Roles = "Provider")]
        public async Task<IActionResult> Delete(int id)
        {
            var listing = await _db.RoomListings.FindAsync(id);
            if (listing == null) return NotFound();
            var me = await _userManager.GetUserAsync(User);
            if (me == null || listing.ProviderId != me.Id) return Forbid();
            return View(listing);
        }

        [Authorize(Roles = "Provider")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var listing = await _db.RoomListings.FindAsync(id);
            if (listing == null) return NotFound();
            var me = await _userManager.GetUserAsync(User);
            if (me == null || listing.ProviderId != me.Id) return Forbid();
            _db.RoomListings.Remove(listing);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [AllowAnonymous]
        public async Task<IActionResult> Search(string? city, decimal? maxRent, int page = 1, int pageSize = 10)
        {
            var query = _db.RoomListings.AsQueryable();
            if (!string.IsNullOrWhiteSpace(city))
                query = query.Where(r => r.City == city);
            if (maxRent.HasValue)
                query = query.Where(r => r.Rent <= maxRent.Value);

            var total = await query.CountAsync();
            var items = await query.OrderByDescending(r => r.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewData["TotalCount"] = total;
            ViewData["Page"] = page;
            ViewData["PageSize"] = pageSize;
            List<int> favIds = new List<int>();
            if (User.Identity?.IsAuthenticated == true)
            {
                var me = await _userManager.GetUserAsync(User);
                if (me != null)
                {
                    favIds = await _db.Favorites
                        .Where(f => f.UserId == me.Id)
                        .Select(f => f.RoomListingId)
                        .ToListAsync();
                }
            }
            ViewData["FavIds"] = favIds;
            return View("Index", items);

        }
    }
}


