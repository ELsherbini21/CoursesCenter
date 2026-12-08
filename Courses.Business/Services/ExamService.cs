using Courses.Business.Common;
using Courses.Business.Dtos;
using Courses.Business.Repositories;
using Courses.DataAccess;
using Courses.DataAccess.Entities;
using Courses.DataAccess.Enums;
using Microsoft.EntityFrameworkCore;

namespace Courses.Business.Services;

public interface IExamService
{
    Task<List<ExamListItem>> GetListAsync(UserContext user);
    Task<List<Lookup>> GetTeacherOptionsAsync(UserContext user);
    Task<ExamDetails?> GetDetailsAsync(int examId, UserContext user);
    Task<Result<int>> CreateAsync(ExamForm form, UserContext user);
    Task<Result> SetOpenAsync(int examId, bool isOpen, UserContext user);
    Task<Result> DeleteAsync(int examId, UserContext user);
    Task<Result<ExamStart>> StartAsync(int examId, string studentUserId);
    Task<Result<int>> SubmitAsync(int attemptId, Dictionary<int, int> answers, string studentUserId);
    Task<ExamResult?> GetResultAsync(int attemptId, UserContext user);
}

public class ExamService(IUnitOfWork unitOfWork) : IExamService
{
    // Extra time for a slow network between the timer reaching zero and the server receiving the answers.
    private static readonly TimeSpan SubmitGrace = TimeSpan.FromMinutes(1);

    private IGenericRepository<Exam> Exams => unitOfWork.Repo<Exam>();
    private IGenericRepository<StudentExam> Attempts => unitOfWork.Repo<StudentExam>();

    /// <summary>Admin sees all exams, a teacher their own, a student the open or already taken ones.</summary>
    public async Task<List<ExamListItem>> GetListAsync(UserContext user)
    {
        var query = Exams.Query();
        var userId = user.UserId;

        if (user.IsTeacher)
            query = query.Where(e => e.Teacher.AppUserId == userId);
        else if (!user.IsAdmin)
            query = query.Where(e =>
                (e.IsOpen && e.Teacher.StudentTeachers.Any(st => st.Student.AppUserId == userId))
                || e.StudentExams.Any(se => se.Student.AppUserId == userId));

        var rows = await query
            .OrderBy(e => e.Course.Name).ThenBy(e => e.Title)
            .Select(e => new
            {
                e.Id,
                e.Title,
                e.DurationMinutes,
                e.IsOpen,
                CourseName = e.Course.Name,
                TeacherName = e.Teacher.AppUser.FirstName + " " + e.Teacher.AppUser.LastName,
                QuestionCount = e.Questions.Count,
                AttemptCount = e.StudentExams.Count,
                Mine = e.StudentExams
                    .Where(se => se.Student.AppUserId == userId)
                    .Select(se => new { se.Id, se.Status, se.Percentage })
                    .FirstOrDefault()
            })
            .ToListAsync();

        return [.. rows.Select(e => new ExamListItem(
            e.Id, e.Title, e.DurationMinutes, e.IsOpen, e.CourseName, e.TeacherName, e.QuestionCount,
            e.AttemptCount, e.Mine?.Id, e.Mine?.Status, e.Mine?.Percentage))];
    }

    public Task<List<Lookup>> GetTeacherOptionsAsync(UserContext user)
    {
        var query = unitOfWork.Repo<Teacher>().Query();
        if (!user.IsAdmin)
            query = query.Where(t => t.AppUserId == user.UserId);

        return query
            .OrderBy(t => t.AppUser.FirstName)
            .Select(t => new Lookup(t.Id, t.AppUser.FirstName + " " + t.AppUser.LastName + " - " + t.Course.Name))
            .ToListAsync();
    }

    public async Task<ExamDetails?> GetDetailsAsync(int examId, UserContext user)
    {
        if (!await CanManageAsync(examId, user)) return null;

        var exam = await Exams.Query().AsNoTracking()
            .Include(e => e.Course)
            .Include(e => e.Teacher).ThenInclude(t => t.AppUser)
            .Include(e => e.Questions).ThenInclude(q => q.Answers)
            .FirstAsync(e => e.Id == examId);

        var attempts = await Attempts.Query()
            .Where(a => a.ExamId == examId && a.Status != ExamAttemptStatus.InProgress)
            .OrderByDescending(a => a.Percentage)
            .Select(a => new AttemptItem(
                a.Id, a.Student.AppUser.FirstName + " " + a.Student.AppUser.LastName, a.Exam.Title,
                a.Score, a.TotalMarks, a.Percentage, a.Grade, a.IsPassed, a.SubmitTime))
            .ToListAsync();

        var questions = exam.Questions
            .OrderBy(q => q.Id)
            .Select(q => new QuestionItem(q.Id, q.Body, q.Mark, q.Type,
                [.. q.Answers.OrderBy(a => a.Id).Select(a => new AnswerItem(a.Id, a.Text, a.IsCorrect))]))
            .ToList();

        return new ExamDetails(
            exam.Id, exam.Title, exam.Course.Name, exam.Teacher.AppUser.FullName, exam.IsOpen, exam.DurationMinutes,
            questions, attempts, await Attempts.AnyAsync(a => a.ExamId == examId));
    }

    public async Task<Result<int>> CreateAsync(ExamForm form, UserContext user)
    {
        var teacher = await unitOfWork.Repo<Teacher>().GetByIdAsync(form.TeacherId);
        if (teacher is null || (!user.IsAdmin && teacher.AppUserId != user.UserId))
            return Result<int>.Fail("You can only create exams for your own course.");

        var exam = new Exam
        {
            Title = form.Title.Trim(),
            DurationMinutes = form.DurationMinutes,
            TeacherId = teacher.Id,
            CourseId = teacher.CourseId
        };
        Exams.Add(exam);
        await unitOfWork.SaveChangesAsync();
        return Result<int>.Ok(exam.Id, "Exam created. Now add the questions.");
    }

    public async Task<Result> SetOpenAsync(int examId, bool isOpen, UserContext user)
    {
        if (!await CanManageAsync(examId, user)) return Result.Fail("Exam not found.");
        if (isOpen && !await unitOfWork.Repo<Question>().AnyAsync(q => q.ExamId == examId))
            return Result.Fail("Add at least one question before opening the exam.");

        var exam = (await Exams.GetByIdAsync(examId))!;
        exam.IsOpen = isOpen;
        await unitOfWork.SaveChangesAsync();
        return Result.Ok(isOpen ? "The exam is now open for students." : "The exam is now closed.");
    }

    public async Task<Result> DeleteAsync(int examId, UserContext user)
    {
        if (!await CanManageAsync(examId, user)) return Result.Fail("Exam not found.");

        // Questions, answers and attempts are removed by the database cascade.
        Exams.Remove((await Exams.GetByIdAsync(examId))!);
        await unitOfWork.SaveChangesAsync();
        return Result.Ok("Exam deleted.");
    }

    public async Task<Result<ExamStart>> StartAsync(int examId, string studentUserId)
    {
        var student = await unitOfWork.Repo<Student>().Query()
            .FirstOrDefaultAsync(s => s.AppUserId == studentUserId);
        if (student is null) return Result<ExamStart>.Fail("Student profile not found.");

        var exam = await Exams.Query().AsNoTracking()
            .Include(e => e.Questions).ThenInclude(q => q.Answers)
            .FirstOrDefaultAsync(e => e.Id == examId);
        if (exam is null) return Result<ExamStart>.Fail("Exam not found.");

        var attempt = await Attempts.Query()
            .FirstOrDefaultAsync(a => a.ExamId == examId && a.StudentId == student.Id);

        if (attempt is null)
        {
            if (!await unitOfWork.Repo<StudentTeacher>().AnyAsync(st => st.StudentId == student.Id && st.TeacherId == exam.TeacherId))
                return Result<ExamStart>.Fail("You are not enrolled with the teacher of this exam.");
            if (!exam.IsOpen) return Result<ExamStart>.Fail("This exam is not open.");
            if (exam.Questions.Count == 0) return Result<ExamStart>.Fail("This exam has no questions yet.");

            // The start time is saved on the server, so reloading the page does not reset the timer.
            attempt = new StudentExam { ExamId = examId, StudentId = student.Id, StartTime = DateTime.UtcNow };
            Attempts.Add(attempt);
            await unitOfWork.SaveChangesAsync();
        }
        else if (attempt.Status != ExamAttemptStatus.InProgress)
        {
            return Result<ExamStart>.Ok(new ExamStart(null, attempt.Id));
        }

        var timeLeft = attempt.StartTime.AddMinutes(exam.DurationMinutes) - DateTime.UtcNow;
        if (timeLeft <= TimeSpan.Zero)
        {
            await GradeAsync(attempt, exam.Questions, [], ExamAttemptStatus.Expired);
            return Result<ExamStart>.Ok(new ExamStart(null, attempt.Id));
        }

        var sheet = new ExamSheet(attempt.Id, exam.Title, (int)timeLeft.TotalSeconds,
            [.. exam.Questions.OrderBy(q => q.Id).Select(q => new SheetQuestion(q.Id, q.Body, q.Mark,
                [.. q.Answers.OrderBy(a => a.Id).Select(a => new Lookup(a.Id, a.Text))]))]);
        return Result<ExamStart>.Ok(new ExamStart(sheet, null));
    }

    public async Task<Result<int>> SubmitAsync(int attemptId, Dictionary<int, int> answers, string studentUserId)
    {
        var attempt = await Attempts.Query()
            .Include(a => a.Exam).ThenInclude(e => e.Questions).ThenInclude(q => q.Answers)
            .FirstOrDefaultAsync(a => a.Id == attemptId && a.Student.AppUserId == studentUserId);
        if (attempt is null) return Result<int>.Fail("Exam attempt not found.");
        if (attempt.Status != ExamAttemptStatus.InProgress)
            return Result<int>.Ok(attempt.Id, "This exam was already submitted.");

        var deadline = attempt.StartTime.AddMinutes(attempt.Exam.DurationMinutes) + SubmitGrace;
        var isLate = DateTime.UtcNow > deadline;

        await GradeAsync(attempt, attempt.Exam.Questions, isLate ? [] : answers,
            isLate ? ExamAttemptStatus.Expired : ExamAttemptStatus.Submitted);

        return Result<int>.Ok(attempt.Id, isLate ? "Time was over, so the answers were not counted." : "Exam submitted.");
    }

    public async Task<ExamResult?> GetResultAsync(int attemptId, UserContext user)
    {
        var attempt = await Attempts.Query().AsNoTracking()
            .Include(a => a.Student).ThenInclude(s => s.AppUser)
            .Include(a => a.Exam).ThenInclude(e => e.Course)
            .Include(a => a.Exam).ThenInclude(e => e.Teacher)
            .Include(a => a.Exam).ThenInclude(e => e.Questions).ThenInclude(q => q.Answers)
            .Include(a => a.StudentAnswers)
            .FirstOrDefaultAsync(a => a.Id == attemptId);

        if (attempt is null || attempt.Status == ExamAttemptStatus.InProgress) return null;

        // Only the student who took it, the teacher of the exam, or an admin.
        var allowed = user.IsAdmin
            || attempt.Student.AppUserId == user.UserId
            || attempt.Exam.Teacher.AppUserId == user.UserId;
        if (!allowed) return null;

        var given = attempt.StudentAnswers.ToDictionary(a => a.QuestionId);
        var questions = attempt.Exam.Questions.OrderBy(q => q.Id).Select(q =>
        {
            given.TryGetValue(q.Id, out var answer);
            return new QuestionResult(q.Body, q.Mark, answer?.MarkObtained ?? 0, answer?.IsCorrect ?? false,
                answer?.SelectedAnswerId,
                [.. q.Answers.OrderBy(a => a.Id).Select(a => new AnswerItem(a.Id, a.Text, a.IsCorrect))]);
        }).ToList();

        var seconds = attempt.SubmitTime is { } submitted ? (int)(submitted - attempt.StartTime).TotalSeconds : 0;
        return new ExamResult(
            attempt.Id, attempt.ExamId, attempt.Exam.Title, attempt.Exam.Course.Name, attempt.Student.AppUser.FullName,
            attempt.Status, attempt.SubmitTime, seconds, attempt.Score, attempt.TotalMarks, attempt.Percentage,
            attempt.Grade, attempt.IsPassed, attempt.CorrectAnswers, attempt.WrongAnswers, attempt.SkippedQuestions, questions);
    }

    private Task<bool> CanManageAsync(int examId, UserContext user) =>
        Exams.AnyAsync(e => e.Id == examId && (user.IsAdmin || e.Teacher.AppUserId == user.UserId));

    // The only grading code. Everything is calculated from the database, never from numbers the browser sends.
    private async Task GradeAsync(
        StudentExam attempt, ICollection<Question> questions, Dictionary<int, int> answers, ExamAttemptStatus status)
    {
        var graded = new List<StudentAnswer>();
        foreach (var question in questions)
        {
            if (!answers.TryGetValue(question.Id, out var answerId)) continue;

            var selected = question.Answers.FirstOrDefault(a => a.Id == answerId);
            if (selected is null) continue; // an answer that belongs to another question

            graded.Add(new StudentAnswer
            {
                StudentExamId = attempt.Id,
                QuestionId = question.Id,
                SelectedAnswerId = selected.Id,
                IsCorrect = selected.IsCorrect,
                MarkObtained = selected.IsCorrect ? question.Mark : 0
            });
        }

        attempt.Status = status;
        attempt.SubmitTime = DateTime.UtcNow;
        attempt.TotalQuestions = questions.Count;
        attempt.CorrectAnswers = graded.Count(a => a.IsCorrect);
        attempt.WrongAnswers = graded.Count - attempt.CorrectAnswers;
        attempt.SkippedQuestions = questions.Count - graded.Count;
        attempt.TotalMarks = questions.Sum(q => q.Mark);
        attempt.Score = graded.Sum(a => a.MarkObtained);
        attempt.Percentage = attempt.TotalMarks == 0 ? 0 : Math.Round(attempt.Score * 100m / attempt.TotalMarks, 2);
        attempt.Grade = GradeScale.For(attempt.Percentage);
        attempt.IsPassed = GradeScale.IsPass(attempt.Percentage);

        unitOfWork.Repo<StudentAnswer>().AddRange(graded);
        await unitOfWork.SaveChangesAsync();
    }
}
