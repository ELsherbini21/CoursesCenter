using Courses.Business.Services;
using Courses.DataAccess;
using Courses.Web.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Courses.Web.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class StudentController(IStudentService studentService) : AppController
{
    public async Task<IActionResult> Index() => View(await studentService.GetAllAsync());

    public async Task<IActionResult> Details(int id)
    {
        var student = await studentService.GetDetailsAsync(id);
        return student is null ? NotFound() : View(student);
    }

    [HttpPost]
    public async Task<IActionResult> Enroll(int id, int courseId, int teacherId, bool isPaid)
    {
        Notify(await studentService.EnrollAsync(id, courseId, teacherId, isPaid));
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> SetPayment(int id, int enrollmentId, bool isPaid)
    {
        Notify(await studentService.SetPaymentAsync(id, enrollmentId, isPaid));
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> RemoveEnrollment(int id, int enrollmentId)
    {
        Notify(await studentService.RemoveEnrollmentAsync(id, enrollmentId));
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        Notify(await studentService.DeleteAsync(id, User.GetUserId()));
        return RedirectToAction(nameof(Index));
    }
}
