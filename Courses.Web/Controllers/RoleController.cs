using Courses.Business.Services;
using Courses.DataAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Courses.Web.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class RoleController(IRoleService roleService) : AppController
{
    public async Task<IActionResult> Index() => View(await roleService.GetRolesAsync());

    [HttpPost]
    public async Task<IActionResult> Create(string name)
    {
        Notify(await roleService.CreateAsync(name));
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Rename(string id, string name)
    {
        Notify(await roleService.RenameAsync(id, name));
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(string id)
    {
        Notify(await roleService.DeleteAsync(id));
        return RedirectToAction(nameof(Index));
    }
}
