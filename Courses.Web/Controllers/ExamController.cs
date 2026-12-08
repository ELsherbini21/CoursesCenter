using Courses.Business.Dtos;
using Courses.Business.Services;
using Courses.DataAccess;
using Courses.Web.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Courses.Web.Controllers;

[Authorize]
public class ExamController(IExamService examService) : AppController
{
    public async Task<IActionResult> Index() => View(await examService.GetListAsync(CurrentUser));

    [Authorize(Roles = AppRoles.AdminOrTeacher)]
    public async Task<IActionResult> Create()
    {
        await LoadTeachersAsync();
        return View(new ExamForm());
    }

    [Authorize(Roles = AppRoles.AdminOrTeacher)]
    [HttpPost]
    public async Task<IActionResult> Create(ExamForm form)
    {
        if (ModelState.IsValid)
        {
            var result = await examService.CreateAsync(form, CurrentUser);
            if (result.Success)
            {
                Notify(result);
                return RedirectToAction(nameof(Details), new { id = result.Value });
            }
            ModelState.AddModelError(string.Empty, result.Message);
        }

        await LoadTeachersAsync();
        return View(form);
    }

    [Authorize(Roles = AppRoles.AdminOrTeacher)]
    public async Task<IActionResult> Details(int id)
    {
        var exam = await examService.GetDetailsAsync(id, CurrentUser);
        return exam is null ? NotFound() : View(exam);
    }

    [Authorize(Roles = AppRoles.AdminOrTeacher)]
    [HttpPost]
    public async Task<IActionResult> SetOpen(int id, bool isOpen)
    {
        Notify(await examService.SetOpenAsync(id, isOpen, CurrentUser));
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Roles = AppRoles.AdminOrTeacher)]
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        Notify(await examService.DeleteAsync(id, CurrentUser));
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = AppRoles.Student)]
    public async Task<IActionResult> Take(int id)
    {
        var result = await examService.StartAsync(id, User.GetUserId());
        if (!result.Success)
        {
            Notify(result);
            return RedirectToAction(nameof(Index));
        }

        return result.Value!.Sheet is { } sheet
            ? View(sheet)
            : RedirectToAction(nameof(Result), new { id = result.Value.FinishedAttemptId });
    }

    // The form sends one field per question: answers[questionId] = answerId.
    [Authorize(Roles = AppRoles.Student)]
    [HttpPost]
    public async Task<IActionResult> Submit(int attemptId, Dictionary<int, int> answers)
    {
        var result = await examService.SubmitAsync(attemptId, answers, User.GetUserId());
        Notify(result);
        return result.Success
            ? RedirectToAction(nameof(Result), new { id = result.Value })
            : RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Result(int id)
    {
        var result = await examService.GetResultAsync(id, CurrentUser);
        return result is null ? NotFound() : View(result);
    }

    private async Task LoadTeachersAsync() =>
        ViewBag.Teachers = new SelectList(
            await examService.GetTeacherOptionsAsync(CurrentUser), nameof(Lookup.Id), nameof(Lookup.Name));
}
