using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RoomBuddy.Models;

namespace RoomBuddy.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var provider = scope.ServiceProvider;

            var context = provider.GetRequiredService<ApplicationDbContext>();
            await context.Database.EnsureCreatedAsync();

            var roleManager = provider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = provider.GetRequiredService<UserManager<ApplicationUser>>();

            string[] roles = new[] { "Admin", "Provider", "Seeker" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            var adminEmail = "admin@roombuddy.local";
            var admin = await userManager.Users.FirstOrDefaultAsync(u => u.Email == adminEmail);
            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "RoomBuddy Admin",
                    City = "AdminCity"
                };
                await userManager.CreateAsync(admin, "Admin@123");
                await userManager.AddToRoleAsync(admin, "Admin");
            }

            if (!context.RoomListings.Any())
            {
                var provider1 = new ApplicationUser { UserName = "prov1@rb.local", Email = "prov1@rb.local", FullName = "Provider One", City = "Pune", FoodPreference = "Veg" };
                var provider2 = new ApplicationUser { UserName = "prov2@rb.local", Email = "prov2@rb.local", FullName = "Provider Two", City = "Mumbai", FoodPreference = "Non-Veg" };
                var seeker1 = new ApplicationUser { UserName = "seek1@rb.local", Email = "seek1@rb.local", FullName = "Seeker One", City = "Pune", FoodPreference = "Veg" };
                var seeker2 = new ApplicationUser { UserName = "seek2@rb.local", Email = "seek2@rb.local", FullName = "Seeker Two", City = "Mumbai", FoodPreference = "Non-Veg" };

                await userManager.CreateAsync(provider1, "Provider@123");
                await userManager.AddToRoleAsync(provider1, "Provider");
                await userManager.CreateAsync(provider2, "Provider@123");
                await userManager.AddToRoleAsync(provider2, "Provider");
                await userManager.CreateAsync(seeker1, "Seeker@123");
                await userManager.AddToRoleAsync(seeker1, "Seeker");
                await userManager.CreateAsync(seeker2, "Seeker@123");
                await userManager.AddToRoleAsync(seeker2, "Seeker");

                var l1 = new RoomListing
                {
                    Title = "Sunny 2BHK near IT Park",
                    Description = "Well-lit, furnished, WiFi included.",
                    City = "Pune",
                    Address = "Baner Road",
                    Rent = 15000,
                    AvailableFrom = DateTime.UtcNow.Date,
                    TotalRooms = 2,
                    VacantRooms = 1,
                    GenderPreference = "Any",
                    ProviderId = provider1.Id,
                    Wifi = true,
                    Furnished = true,
                    Parking = false
                };

                var l2 = new RoomListing
                {
                    Title = "Cozy 1BHK near Metro",
                    Description = "Close to metro, good for students.",
                    City = "Mumbai",
                    Address = "Andheri East",
                    Rent = 20000,
                    AvailableFrom = DateTime.UtcNow.Date,
                    TotalRooms = 1,
                    VacantRooms = 1,
                    GenderPreference = "Any",
                    ProviderId = provider2.Id,
                    Wifi = true,
                    Furnished = false,
                    Parking = true
                };

                context.RoomListings.AddRange(l1, l2);
                await context.SaveChangesAsync();
            }
        }
    }
}


