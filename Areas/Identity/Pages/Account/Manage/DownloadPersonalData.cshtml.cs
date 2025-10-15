using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RoomBuddy.Models;

namespace RoomBuddy.Areas.Identity.Pages.Account.Manage
{
    [Authorize]
    public class DownloadPersonalDataModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public DownloadPersonalDataModel(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }

            var sb = new StringBuilder();
            sb.AppendLine($"FullName: {user.FullName}");
            sb.AppendLine($"Email: {user.Email}");
            sb.AppendLine($"City: {user.City}");
            sb.AppendLine($"FoodPreference: {user.FoodPreference}");
            sb.AppendLine($"Lifestyle: {user.Lifestyle}");
            sb.AppendLine($"Smoking: {user.Smoking}");
            sb.AppendLine($"Drinking: {user.Drinking}");

            var bytes = Encoding.UTF8.GetBytes(sb.ToString());
            return File(bytes, "text/plain", "RoomBuddy_PersonalData.txt");
        }
    }
}


