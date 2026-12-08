using Courses.Business.Dtos;
using Courses.Business.Services;
using Courses.DataAccess.Entities;
using Courses.Web.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Courses.Web.Controllers;

[Authorize]
public class AccountController(
    IAccountService accountService,
    ICourseService courseService,
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager) : AppController
{
    [AllowAnonymous]
    public IActionResult SignIn(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");

        ViewBag.ReturnUrl = returnUrl;
        return View(new SignInForm());
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> SignIn(SignInForm form, string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        if (!ModelState.IsValid) return View(form);

        // The same message for a wrong email and a wrong password, so nobody can test which emails exist.
        var error = "Wrong email or password.";
        var user = await userManager.FindByEmailAsync(form.Email);
        if (user is not null)
        {
            var result = await signInManager.PasswordSignInAsync(user, form.Password, form.RememberMe, lockoutOnFailure: true);
            if (result.Succeeded)
            {
                user.LastLoginDate = DateTime.UtcNow;
                await userManager.UpdateAsync(user);
                // Only addresses inside this site are followed.
                return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction("Index", "Home");
            }
            if (result.IsLockedOut) error = "Too many attempts. Try again in a few minutes.";
        }

        ModelState.AddModelError(string.Empty, error);
        return View(form);
    }

    [AllowAnonymous]
    public async Task<IActionResult> SignUp()
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");

        await LoadSignUpListsAsync();
        return View(new SignUpForm());
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> SignUp(SignUpForm form)
    {
        if (ModelState.IsValid)
        {
            var result = await accountService.RegisterAsync(form);
            if (result.Success)
            {
                await signInManager.SignInAsync(result.Value!, isPersistent: false);
                Notify(result);
                return RedirectToAction("Index", "Home");
            }
            ModelState.AddModelError(string.Empty, result.Message);
        }

        await LoadSignUpListsAsync();
        return View(form);
    }

    [HttpPost]
    [ActionName("SignOut")]
    public async Task<IActionResult> SignOutUser()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction(nameof(SignIn));
    }

    public async Task<IActionResult> Profile(string? id = null)
    {
        id ??= User.GetUserId();
        if (!CanAccess(id)) return Forbid();

        var profile = await accountService.GetProfileAsync(id);
        if (profile is null) return NotFound();

        ViewBag.Cities = new SelectList(await accountService.GetCitiesAsync(), nameof(Lookup.Id), nameof(Lookup.Name));
        return View(profile);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateProfile([Bind(Prefix = "Form")] ProfileForm form)
    {
        if (!CanAccess(form.UserId)) return Forbid();

        if (ModelState.IsValid)
            Notify(await accountService.UpdateProfileAsync(form));
        else
            TempData["Error"] = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));

        return RedirectToAction(nameof(Profile), new { id = form.UserId });
    }

    [HttpPost]
    public async Task<IActionResult> UploadPicture(string userId, IFormFile? picture)
    {
        if (!CanAccess(userId)) return Forbid();

        Notify(await accountService.UpdatePictureAsync(userId, picture));
        return RedirectToAction(nameof(Profile), new { id = userId });
    }

    // A user may see and change only their own profile; an admin may change any.
    private bool CanAccess(string userId) => CurrentUser.IsAdmin || userId == User.GetUserId();

    private async Task LoadSignUpListsAsync()
    {
        ViewBag.Cities = new SelectList(await accountService.GetCitiesAsync(), nameof(Lookup.Id), nameof(Lookup.Name));
        ViewBag.Courses = new SelectList(await courseService.GetLookupAsync(), nameof(Lookup.Id), nameof(Lookup.Name));
    }
}
