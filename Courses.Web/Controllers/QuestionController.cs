using Courses.Business.Dtos;
using Courses.Business.Services;
using Courses.DataAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Courses.Web.Controllers;

[Authorize(Roles = AppRoles.AdminOrTeacher)]
public class QuestionController(IQuestionService questionService) : AppController
{
    public IActionResult Create(int examId) => View("Form", new QuestionForm { ExamId = examId });

    public async Task<IActionResult> Edit(int id)
    {
        var form = await questionService.GetFormAsync(id, CurrentUser);
        return form is null ? NotFound() : View("Form", form);
    }

    [HttpPost]
    public async Task<IActionResult> Save(QuestionForm form)
    {
        if (ModelState.IsValid)
        {
            var result = await questionService.SaveAsync(form, CurrentUser);
            if (result.Success)
            {
                Notify(result);
                return RedirectToAction("Details", "Exam", new { id = form.ExamId });
            }
            ModelState.AddModelError(string.Empty, result.Message);
        }

        return View("Form", form);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, int examId)
    {
        Notify(await questionService.DeleteAsync(id, CurrentUser));
        return RedirectToAction("Details", "Exam", new { id = examId });
    }
}
