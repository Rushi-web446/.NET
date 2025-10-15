using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RoomBuddy.Models;

namespace RoomBuddy.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class RegisterModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public RegisterModel(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new InputModel();

        public class InputModel
        {
            [Required(ErrorMessage = "Full name is required")]
            [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters")]
            [Display(Name = "Full Name")]
            public string FullName { get; set; } = string.Empty;

            [Required(ErrorMessage = "Email is required")]
            [EmailAddress(ErrorMessage = "Please enter a valid email address")]
            [Display(Name = "Email")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "Password is required")]
            [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "Password")]
            public string Password { get; set; } = string.Empty;

            [Required(ErrorMessage = "Confirm password is required")]
            [DataType(DataType.Password)]
            [Display(Name = "Confirm password")]
            [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
            public string ConfirmPassword { get; set; } = string.Empty;

            [Required(ErrorMessage = "Please select a role")]
            [RegularExpression("^(Provider|Seeker)$", ErrorMessage = "Please select either Provider or Seeker")]
            [Display(Name = "Role")]
            public string Role { get; set; } = string.Empty;

            [Required(ErrorMessage = "City is required")]
            [StringLength(80)]
            public string City { get; set; } = string.Empty;

            [Required(ErrorMessage = "Food preference is required")]
            [StringLength(50)]
            public string? FoodPreference { get; set; }

            [Required(ErrorMessage = "Lifestyle is required")]
            [StringLength(100)]
            public string? Lifestyle { get; set; }

            public bool Smoking { get; set; }
            public bool Drinking { get; set; }
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (string.IsNullOrEmpty(Input.Role) || (Input.Role != "Provider" && Input.Role != "Seeker"))
            {
                ModelState.AddModelError(nameof(Input.Role), "Please select a valid role (Provider or Seeker)");
                return Page();
            }

            var existingUser = await _userManager.FindByEmailAsync(Input.Email);
            if (existingUser != null)
            {
                ModelState.AddModelError(nameof(Input.Email), "A user with this email already exists.");
                return Page();
            }

            var user = new ApplicationUser
            {
                UserName = Input.Email,
                Email = Input.Email,
                FullName = Input.FullName,
                City = Input.City,
                FoodPreference = Input.FoodPreference,
                Lifestyle = Input.Lifestyle,
                Smoking = Input.Smoking,
                Drinking = Input.Drinking,
                EmailConfirmed = true 
            };

            var result = await _userManager.CreateAsync(user, Input.Password);
            if (result.Succeeded)
            {
                try
                {
                    if (!await _roleManager.RoleExistsAsync(Input.Role))
                    {
                        await _roleManager.CreateAsync(new IdentityRole(Input.Role));
                    }

                    var roleResult = await _userManager.AddToRoleAsync(user, Input.Role);
                    if (!roleResult.Succeeded)
                    {
                        await _userManager.DeleteAsync(user);
                        foreach (var error in roleResult.Errors)
                        {
                            ModelState.AddModelError(string.Empty, $"Role assignment failed: {error.Description}");
                        }
                        return Page();
                    }

                    await _signInManager.SignInAsync(user, isPersistent: false);

                    return Input.Role switch
                    {
                        "Provider" => RedirectToAction("ProviderDashboard", "Home"),
                        "Seeker" => RedirectToAction("SeekerDashboard", "Home"),
                        _ => RedirectToAction("Index", "Home")
                    };
                }
                catch (Exception ex)
                {
                    await _userManager.DeleteAsync(user);
                    ModelState.AddModelError(string.Empty, $"Registration failed: {ex.Message}");
                    return Page();
                }
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return Page();
        }
    }
}
