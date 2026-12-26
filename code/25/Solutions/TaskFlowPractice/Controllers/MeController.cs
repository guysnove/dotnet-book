using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Models;
using TaskFlow.Services;

namespace TaskFlow.Controllers;

// Practice: "my account" pages. No [AllowAnonymous]: the fallback policy requires a signed-in user.
[Route("me")]
public class MeController : Controller
{
    private readonly AccountService _accounts;
    private readonly ICurrentUser _user;

    public MeController(AccountService accounts, ICurrentUser user)
    {
        _accounts = accounts;
        _user = user;
    }

    // GET /me
    [HttpGet("")]
    public async Task<IActionResult> Profile()
    {
        var user = await _accounts.FindAsync(_user.Id);
        if (user is null)
        {
            return NotFound();
        }
        return View(new ProfileInput { DisplayName = user.DisplayName });
    }

    // POST /me  Practice A
    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(ProfileInput input)
    {
        if (!ModelState.IsValid)
        {
            return View(input);
        }
        var user = await _accounts.RenameAsync(_user.Id, input.DisplayName!);
        if (user is null)
        {
            return NotFound();
        }
        // The name in the cookie is a copy made at sign-in. Sign in again, so the copy is updated.
        bool persistent = (await HttpContext.AuthenticateAsync()).Properties?.IsPersistent == true;
        await AccountController.SignInWithCookieAsync(HttpContext, user, persistent);
        TempData["Message"] = "Your name was saved.";
        return RedirectToAction(nameof(Profile));
    }

    // GET /me/password
    [HttpGet("password")]
    public IActionResult Password() => View(new ChangePasswordInput());

    // POST /me/password  Practice B
    [HttpPost("password")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Password(ChangePasswordInput input)
    {
        if (!ModelState.IsValid)
        {
            return View(input);
        }
        if (!await _accounts.ChangePasswordAsync(_user.Id, input.CurrentPassword!, input.NewPassword!))
        {
            ModelState.AddModelError(nameof(input.CurrentPassword), "That isn't your current password.");
            return View(input);
        }
        TempData["Message"] = "Your password was changed.";
        return RedirectToAction(nameof(Profile));
    }
}
