using System.ComponentModel.DataAnnotations;
using BalikMoSinta.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BalikMoSinta.Web.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class RegisterModel(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    ILogger<RegisterModel> logger) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ReturnUrl { get; set; }

    public class InputModel
    {
        [Required]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(256)]
        [RegularExpression(@"^[A-Za-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[A-Za-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[A-Za-z0-9](?:[A-Za-z0-9-]{0,61}[A-Za-z0-9])?\.)+[A-Za-z0-9](?:[A-Za-z0-9-]{0,61}[A-Za-z0-9])?$", ErrorMessage = "Enter a valid email address.")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        [RegularExpression(@"^(?:09(?:[\s()-]*[0-9]){9}|\+63[\s()-]*9(?:[\s()-]*[0-9]){9})$", ErrorMessage = "Enter an 11-digit mobile number starting with 09 or a +63 number.")]
        [Display(Name = "Contact Number")]
        public string ContactNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at most {1} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public void OnGet(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        returnUrl ??= Url.Content("~/");

        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (!PhilippineMobileNumber.TryNormalize(Input.ContactNumber, out var normalizedContactNumber))
        {
            ModelState.AddModelError($"{nameof(Input)}.{nameof(Input.ContactNumber)}", "Enter an 11-digit mobile number starting with 09 or a +63 number.");
            return Page();
        }

        var user = new ApplicationUser
        {
            UserName = Input.Email.Trim(),
            Email = Input.Email.Trim(),
            FullName = Input.FullName.Trim(),
            ContactNumber = normalizedContactNumber
        };

        var result = await userManager.CreateAsync(user, Input.Password);
        if (result.Succeeded)
        {
            logger.LogInformation("User created a new account with password.");
            await signInManager.SignInAsync(user, isPersistent: false);
            return LocalRedirect(returnUrl);
        }

        foreach (var error in result.Errors)
        {
            if (error.Code == "DuplicateUserName")
            {
                continue;
            }

            ModelState.AddModelError(string.Empty, error.Description);
        }

        return Page();
    }
}

internal static class PhilippineMobileNumber
{
    public static bool TryNormalize(string? value, out string normalizedNumber)
    {
        normalizedNumber = string.Empty;
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        var input = value.Trim();
        if (input.StartsWith("+", StringComparison.Ordinal) &&
            !input.StartsWith("+63", StringComparison.Ordinal))
        {
            return false;
        }

        if (input.Any(character =>
                !(character is >= '0' and <= '9' or '+' or '-' or '(' or ')' || char.IsWhiteSpace(character))))
        {
            return false;
        }

        var plusIndex = input.IndexOf('+');
        if (plusIndex > 0 || plusIndex != input.LastIndexOf('+'))
        {
            return false;
        }

        var digits = new string(input.Where(character => character is >= '0' and <= '9').ToArray());

        if (input.StartsWith("+63", StringComparison.Ordinal))
        {
            if (digits.Length != 12 || !digits.StartsWith("639", StringComparison.Ordinal))
            {
                return false;
            }

            normalizedNumber = $"0{digits[2..]}";
            return true;
        }

        if (digits.Length != 11 || !digits.StartsWith("09", StringComparison.Ordinal))
        {
            return false;
        }

        normalizedNumber = digits;
        return true;
    }
}
