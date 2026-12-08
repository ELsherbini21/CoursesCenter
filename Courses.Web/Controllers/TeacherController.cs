using Courses.Business.Services;
using Courses.DataAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Courses.Web.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class TeacherController(ITeacherService teacherService, ICourseService courseService) : AppController
{
    public async Task<IActionResult> Index()
    {
        ViewBag.Courses = await courseService.GetLookupAsync();
        ViewBag.Unassigned = await teacherService.GetUnassignedAsync();
        return View(await teacherService.GetAllAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Assign(string userId, int courseId)
    {
        Notify(await teacherService.AssignCourseAsync(userId, courseId));
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> ChangeCourse(int id, int courseId)
    {
        Notify(await teacherService.ChangeCourseAsync(id, courseId));
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        Notify(await teacherService.RemoveAsync(id));
        return RedirectToAction(nameof(Index));
    }
}
