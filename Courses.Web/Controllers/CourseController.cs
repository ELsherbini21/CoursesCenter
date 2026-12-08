using Courses.Business.Dtos;
using Courses.Business.Services;
using Courses.DataAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Courses.Web.Controllers;

[Authorize]
public class CourseController(ICourseService courseService) : AppController
{
    public async Task<IActionResult> Index() => View(await courseService.GetAllAsync());

    [Authorize(Roles = AppRoles.Admin)]
    public IActionResult Create() => View("Form", new CourseForm());

    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Edit(int id)
    {
        var form = await courseService.GetFormAsync(id);
        return form is null ? NotFound() : View("Form", form);
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpPost]
    public async Task<IActionResult> Save(CourseForm form)
    {
        if (!ModelState.IsValid) return View("Form", form);

        var result = await courseService.SaveAsync(form);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View("Form", form);
        }

        Notify(result);
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        Notify(await courseService.DeleteAsync(id));
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Called by the browser while typing the name.</summary>
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> ValidateName(string name, int id) =>
        await courseService.NameExistsAsync(name ?? string.Empty, id)
            ? Json($"A course named '{name}' already exists.")
            : Json(true);
}
