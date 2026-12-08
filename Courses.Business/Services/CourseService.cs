using Courses.Business.Common;
using Courses.Business.Dtos;
using Courses.Business.Repositories;
using Courses.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace Courses.Business.Services;

public interface ICourseService
{
    Task<List<CourseListItem>> GetAllAsync();
    Task<List<Lookup>> GetLookupAsync();
    Task<CourseForm?> GetFormAsync(int id);
    Task<bool> NameExistsAsync(string name, int exceptId);
    Task<Result> SaveAsync(CourseForm form);
    Task<Result> DeleteAsync(int id);
}

public class CourseService(IUnitOfWork unitOfWork) : ICourseService
{
    private IGenericRepository<Course> Courses => unitOfWork.Repo<Course>();

    public Task<List<CourseListItem>> GetAllAsync() =>
        Courses.Query()
            .OrderBy(c => c.Name)
            .Select(c => new CourseListItem(
                c.Id, c.Name, c.TotalHoursPerMonth, c.Price, c.StartDate, c.EndDate,
                c.Teachers.Count, c.StudentCourses.Count))
            .ToListAsync();

    public Task<List<Lookup>> GetLookupAsync() =>
        Courses.Query().OrderBy(c => c.Name).Select(c => new Lookup(c.Id, c.Name)).ToListAsync();

    public Task<CourseForm?> GetFormAsync(int id) =>
        Courses.Query()
            .Where(c => c.Id == id)
            .Select(c => new CourseForm
            {
                Id = c.Id,
                Name = c.Name,
                TotalHoursPerMonth = c.TotalHoursPerMonth,
                Price = c.Price,
                StartDate = c.StartDate,
                EndDate = c.EndDate
            })
            .FirstOrDefaultAsync();

    // SQL Server compares text without caring about capital letters, so no ToLower is needed.
    public Task<bool> NameExistsAsync(string name, int exceptId) =>
        Courses.AnyAsync(c => c.Name == name.Trim() && c.Id != exceptId);

    public async Task<Result> SaveAsync(CourseForm form)
    {
        if (await NameExistsAsync(form.Name, form.Id))
            return Result.Fail($"A course named '{form.Name}' already exists.");

        var course = form.Id == 0 ? new Course() : await Courses.GetByIdAsync(form.Id);
        if (course is null) return Result.Fail("Course not found.");

        course.Name = form.Name.Trim();
        course.TotalHoursPerMonth = form.TotalHoursPerMonth;
        course.Price = form.Price;
        course.StartDate = form.StartDate;
        course.EndDate = form.EndDate;

        if (form.Id == 0) Courses.Add(course);
        await unitOfWork.SaveChangesAsync();
        return Result.Ok(form.Id == 0 ? "Course created." : "Course updated.");
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var course = await Courses.GetByIdAsync(id);
        if (course is null) return Result.Fail("Course not found.");

        if (await unitOfWork.Repo<Teacher>().AnyAsync(t => t.CourseId == id))
            return Result.Fail("This course has teachers. Move or remove them first.");
        if (await unitOfWork.Repo<StudentCourse>().AnyAsync(sc => sc.CourseId == id))
            return Result.Fail("This course has enrolled students. Remove the enrollments first.");

        Courses.Remove(course);
        await unitOfWork.SaveChangesAsync();
        return Result.Ok("Course deleted.");
    }
}
