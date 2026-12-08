using Courses.Business.Common;
using Courses.Business.Dtos;
using Courses.Business.Repositories;
using Courses.DataAccess.Entities;
using Courses.DataAccess.Enums;
using Microsoft.EntityFrameworkCore;

namespace Courses.Business.Services;

public interface IDashboardService
{
    Task<Dashboard> GetAsync(UserContext user);
}

/// <summary>Numbers and charts for the home page. All counting is done by SQL Server.</summary>
public class DashboardService(IUnitOfWork unitOfWork) : IDashboardService
{
    private static readonly string[] Grades = ["A+", "A", "B", "C", "D", "F"];

    public Task<Dashboard> GetAsync(UserContext user) =>
        user.IsAdmin ? GetAdminAsync()
        : user.IsTeacher ? GetTeacherAsync(user.UserId)
        : GetStudentAsync(user.UserId);

    private async Task<Dashboard> GetAdminAsync()
    {
        var enrollments = unitOfWork.Repo<StudentCourse>().Query();
        List<Stat> stats =
        [
            new("Students", await Count(unitOfWork.Repo<Student>().Query()), "bi-mortarboard"),
            new("Teachers", await Count(unitOfWork.Repo<Teacher>().Query()), "bi-person-badge"),
            new("Courses", await Count(unitOfWork.Repo<Course>().Query()), "bi-journal-bookmark"),
            new("Unpaid enrollments", await Count(enrollments.Where(e => !e.IsPaid)), "bi-cash-coin")
        ];

        var perCourse = await unitOfWork.Repo<Course>().Query()
            .OrderBy(c => c.Name)
            .Select(c => new { c.Name, Total = c.StudentCourses.Count })
            .ToListAsync();

        var attempts = Finished();
        return new Dashboard(stats,
            [
                new Chart("Students per course", "bar", [.. perCourse.Select(c => c.Name)], [.. perCourse.Select(c => c.Total)]),
                await GradeChartAsync(attempts)
            ],
            await RecentAsync(attempts));
    }

    private async Task<Dashboard> GetTeacherAsync(string userId)
    {
        var exams = unitOfWork.Repo<Exam>().Query().Where(e => e.Teacher.AppUserId == userId);
        var attempts = Finished().Where(a => a.Exam.Teacher.AppUserId == userId);

        List<Stat> stats =
        [
            new("My students", await Count(unitOfWork.Repo<StudentTeacher>().Query().Where(st => st.Teacher.AppUserId == userId)), "bi-mortarboard"),
            new("My exams", await Count(exams), "bi-card-checklist"),
            new("Open exams", await Count(exams.Where(e => e.IsOpen)), "bi-unlock"),
            new("Average score", await AverageAsync(attempts), "bi-graph-up")
        ];

        return new Dashboard(stats, [await GradeChartAsync(attempts), await PassChartAsync(attempts)], await RecentAsync(attempts));
    }

    private async Task<Dashboard> GetStudentAsync(string userId)
    {
        var attempts = Finished().Where(a => a.Student.AppUserId == userId);
        var waiting = unitOfWork.Repo<Exam>().Query().Where(e => e.IsOpen
            && e.Teacher.StudentTeachers.Any(st => st.Student.AppUserId == userId)
            && e.StudentExams.All(se => se.Student.AppUserId != userId));

        List<Stat> stats =
        [
            new("My courses", await Count(unitOfWork.Repo<StudentCourse>().Query().Where(sc => sc.Student.AppUserId == userId)), "bi-journal-bookmark"),
            new("Exams waiting", await Count(waiting), "bi-hourglass-split"),
            new("Exams finished", await Count(attempts), "bi-check2-circle"),
            new("Average score", await AverageAsync(attempts), "bi-graph-up")
        ];

        return new Dashboard(stats, [await PassChartAsync(attempts)], await RecentAsync(attempts));
    }

    private IQueryable<StudentExam> Finished() =>
        unitOfWork.Repo<StudentExam>().Query().Where(a => a.Status != ExamAttemptStatus.InProgress);

    private static async Task<string> Count<T>(IQueryable<T> query) => (await query.CountAsync()).ToString();

    private static async Task<string> AverageAsync(IQueryable<StudentExam> attempts)
    {
        var average = await attempts.AverageAsync(a => (decimal?)a.Percentage);
        return average is null ? "-" : $"{Math.Round(average.Value)}%";
    }

    private static async Task<Chart> GradeChartAsync(IQueryable<StudentExam> attempts)
    {
        var counts = await attempts.GroupBy(a => a.Grade)
            .Select(g => new { g.Key, Total = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Total);

        return new Chart("Grades", "bar", [.. Grades], [.. Grades.Select(g => counts.GetValueOrDefault(g))]);
    }

    private static async Task<Chart> PassChartAsync(IQueryable<StudentExam> attempts) =>
        new("Passed and failed", "doughnut", ["Passed", "Failed"],
            [await attempts.CountAsync(a => a.IsPassed), await attempts.CountAsync(a => !a.IsPassed)]);

    private static Task<List<AttemptItem>> RecentAsync(IQueryable<StudentExam> attempts) =>
        attempts.OrderByDescending(a => a.SubmitTime)
            .Take(8)
            .Select(a => new AttemptItem(
                a.Id, a.Student.AppUser.FirstName + " " + a.Student.AppUser.LastName, a.Exam.Title,
                a.Score, a.TotalMarks, a.Percentage, a.Grade, a.IsPassed, a.SubmitTime))
            .ToListAsync();
}
