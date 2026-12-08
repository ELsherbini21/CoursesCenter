using Courses.Business.Services;
using Courses.DataAccess;
using Courses.Web.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Courses.Web.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class UserRoleController(IRoleService roleService) : AppController
{
    public async Task<IActionResult> Index()
    {
        ViewBag.Roles = await roleService.GetRolesAsync();
        return View(await roleService.GetUsersAsync());
    }

    [HttpPost]
    public async Task<IActionResult> SetRole(string userId, string roleName)
    {
        Notify(await roleService.SetUserRoleAsync(userId, roleName, User.GetUserId()));
        return RedirectToAction(nameof(Index));
    }
}
