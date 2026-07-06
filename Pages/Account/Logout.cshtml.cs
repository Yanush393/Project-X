using AutoMors.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AutoMors.Pages.Account;

public class LogoutModel : PageModel
{
    private readonly SignInManager<User> _signIn;
    public LogoutModel(SignInManager<User> signIn) => _signIn = signIn;

    public async Task<IActionResult> OnPostAsync()
    {
        await _signIn.SignOutAsync();
        return RedirectToPage("/Index");
    }
}
