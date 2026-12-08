using Courses.Business.Common;
using Courses.Business.Dtos;
using Courses.Business.Repositories;
using Courses.DataAccess.Entities;
using Courses.DataAccess.Enums;
using Microsoft.EntityFrameworkCore;

namespace Courses.Business.Services;

public interface IQuestionService
{
    Task<QuestionForm?> GetFormAsync(int questionId, UserContext user);
    Task<Result> SaveAsync(QuestionForm form, UserContext user);
    Task<Result> DeleteAsync(int questionId, UserContext user);
}

public class QuestionService(IUnitOfWork unitOfWork) : IQuestionService
{
    private const string Locked = "Students already took this exam, so its questions cannot change.";

    private IGenericRepository<Question> Questions => unitOfWork.Repo<Question>();

    public async Task<QuestionForm?> GetFormAsync(int questionId, UserContext user)
    {
        var question = await Questions.Query().AsNoTracking()
            .Include(q => q.Answers)
            .FirstOrDefaultAsync(q => q.Id == questionId
                && (user.IsAdmin || q.Exam.Teacher.AppUserId == user.UserId));
        if (question is null) return null;

        var answers = question.Answers.OrderBy(a => a.Id).ToList();
        return new QuestionForm
        {
            Id = question.Id,
            ExamId = question.ExamId,
            Body = question.Body,
            Mark = question.Mark,
            Type = question.Type,
            Options = question.Type == QuestionType.Mcq ? [.. answers.Select(a => a.Text)] : [],
            CorrectIndex = Math.Max(0, answers.FindIndex(a => a.IsCorrect))
        };
    }

    public async Task<Result> SaveAsync(QuestionForm form, UserContext user)
    {
        if (!await CanManageExamAsync(form.ExamId, user)) return Result.Fail("Exam not found.");
        if (await IsLockedAsync(form.ExamId)) return Result.Fail(Locked);

        var (texts, correct, error) = ReadAnswers(form);
        if (error is not null) return Result.Fail(error);

        var question = form.Id is null
            ? new Question { ExamId = form.ExamId }
            : await Questions.Query().Include(q => q.Answers)
                .FirstOrDefaultAsync(q => q.Id == form.Id && q.ExamId == form.ExamId);
        if (question is null) return Result.Fail("Question not found.");

        question.Body = form.Body.Trim();
        question.Mark = form.Mark;
        question.Type = form.Type;

        // Existing answer rows are updated in place; extra ones are added and surplus ones removed.
        var existing = question.Answers.OrderBy(a => a.Id).ToList();
        for (var i = 0; i < texts.Count; i++)
        {
            if (i < existing.Count)
            {
                existing[i].Text = texts[i];
                existing[i].IsCorrect = i == correct;
            }
            else
            {
                question.Answers.Add(new Answer { Text = texts[i], IsCorrect = i == correct });
            }
        }
        unitOfWork.Repo<Answer>().RemoveRange(existing.Skip(texts.Count));

        if (form.Id is null) Questions.Add(question);
        await unitOfWork.SaveChangesAsync();
        return Result.Ok(form.Id is null ? "Question added." : "Question updated.");
    }

    public async Task<Result> DeleteAsync(int questionId, UserContext user)
    {
        var question = await Questions.GetByIdAsync(questionId);
        if (question is null || !await CanManageExamAsync(question.ExamId, user))
            return Result.Fail("Question not found.");
        if (await IsLockedAsync(question.ExamId)) return Result.Fail(Locked);

        Questions.Remove(question);
        await unitOfWork.SaveChangesAsync();
        return Result.Ok("Question deleted.");
    }

    private static (List<string> Texts, int Correct, string? Error) ReadAnswers(QuestionForm form)
    {
        if (form.Type == QuestionType.TrueFalse)
        {
            return form.CorrectIndex is 0 or 1
                ? (["True", "False"], form.CorrectIndex, null)
                : ([], 0, "Choose True or False as the correct answer.");
        }

        var correctText = form.Options.ElementAtOrDefault(form.CorrectIndex)?.Trim();
        var texts = form.Options.Where(o => !string.IsNullOrWhiteSpace(o)).Select(o => o!.Trim()).ToList();

        if (texts.Count < 2) return ([], 0, "A multiple choice question needs at least two answers.");
        if (texts.Distinct(StringComparer.OrdinalIgnoreCase).Count() != texts.Count)
            return ([], 0, "Two answers are the same.");
        if (string.IsNullOrEmpty(correctText)) return ([], 0, "Mark one of the filled answers as correct.");

        return (texts, texts.IndexOf(correctText), null);
    }

    private Task<bool> CanManageExamAsync(int examId, UserContext user) =>
        unitOfWork.Repo<Exam>().AnyAsync(e => e.Id == examId && (user.IsAdmin || e.Teacher.AppUserId == user.UserId));

    private Task<bool> IsLockedAsync(int examId) =>
        unitOfWork.Repo<StudentExam>().AnyAsync(a => a.ExamId == examId);
}
