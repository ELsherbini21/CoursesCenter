using Courses.Business.Common;
using Courses.Business.Dtos;
using Courses.Business.Repositories;
using Courses.DataAccess;
using Courses.DataAccess.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Courses.Business.Services;

public interface ITeacherService
{
    Task<List<TeacherListItem>> GetAllAsync();
    Task<List<UnassignedTeacher>> GetUnassignedAsync();
    Task<Result> AssignCourseAsync(string userId, int courseId);
    Task<Result> ChangeCourseAsync(int teacherId, int courseId);
    Task<Result> RemoveAsync(int teacherId);
    Task<Result> RemoveByUserAsync(string userId);
}

public class TeacherService(IUnitOfWork unitOfWork, UserManager<AppUser> userManager, IChatService chatService)
    : ITeacherService
{
    private IGenericRepository<Teacher> Teachers => unitOfWork.Repo<Teacher>();

    public Task<List<TeacherListItem>> GetAllAsync() =>
        Teachers.Query()
            .OrderBy(t => t.AppUser.FirstName)
            .Select(t => new TeacherListItem(
                t.Id, t.AppUser.FirstName + " " + t.AppUser.LastName, t.AppUser.Email!, t.AppUser.PhoneNumber,
                t.CourseId, t.Course.Name, t.StudentTeachers.Count, t.Exams.Count, t.AppUser.ProfilePicturePath))
            .ToListAsync();

    /// <summary>Users with the Teacher role who have no course yet.</summary>
    public async Task<List<UnassignedTeacher>> GetUnassignedAsync()
    {
        var assigned = await Teachers.Query().Select(t => t.AppUserId).ToListAsync();
        var users = await userManager.GetUsersInRoleAsync(AppRoles.Teacher);

        return [.. users.Where(u => !assigned.Contains(u.Id))
            .OrderBy(u => u.FirstName)
            .Select(u => new UnassignedTeacher(u.Id, u.FullName, u.Email!))];
    }

    public async Task<Result> AssignCourseAsync(string userId, int courseId)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null || !await userManager.IsInRoleAsync(user, AppRoles.Teacher))
            return Result.Fail("This user does not have the Teacher role.");
        if (!await unitOfWork.Repo<Course>().AnyAsync(c => c.Id == courseId))
            return Result.Fail("Course not found.");
        if (await Teachers.AnyAsync(t => t.AppUserId == userId))
            return Result.Fail("This teacher already has a course.");

        var teacher = new Teacher { AppUserId = userId, CourseId = courseId };
        Teachers.Add(teacher);
        await unitOfWork.SaveChangesAsync();
        await chatService.EnsureTeacherGroupAsync(teacher.Id);
        return Result.Ok($"{user.FullName} was assigned to the course.");
    }

    public async Task<Result> ChangeCourseAsync(int teacherId, int courseId)
    {
        var teacher = await Teachers.GetByIdAsync(teacherId);
        if (teacher is null) return Result.Fail("Teacher not found.");
        if (teacher.CourseId == courseId) return Result.Ok("Nothing to change.");
        if (!await unitOfWork.Repo<Course>().AnyAsync(c => c.Id == courseId))
            return Result.Fail("Course not found.");
        if (await unitOfWork.Repo<StudentTeacher>().AnyAsync(st => st.TeacherId == teacherId))
            return Result.Fail("This teacher has students. Remove their enrollments first.");
        if (await unitOfWork.Repo<Exam>().AnyAsync(e => e.TeacherId == teacherId))
            return Result.Fail("This teacher has exams for the current course. Delete them first.");

        teacher.CourseId = courseId;
        await unitOfWork.SaveChangesAsync();

        // The group is named after the course, so it is created again.
        await chatService.DeleteTeacherGroupAsync(teacherId);
        await chatService.EnsureTeacherGroupAsync(teacherId);
        return Result.Ok("The teacher's course was changed.");
    }

    public async Task<Result> RemoveByUserAsync(string userId)
    {
        var teacher = await Teachers.Query().FirstOrDefaultAsync(t => t.AppUserId == userId);
        return teacher is null ? Result.Ok() : await RemoveAsync(teacher.Id);
    }

    /// <summary>Removes the teacher profile. The login account stays.</summary>
    public async Task<Result> RemoveAsync(int teacherId)
    {
        var teacher = await Teachers.GetByIdAsync(teacherId);
        if (teacher is null) return Result.Fail("Teacher not found.");

        // Check everything BEFORE deleting anything.
        if (await unitOfWork.Repo<StudentTeacher>().AnyAsync(st => st.TeacherId == teacherId))
            return Result.Fail("This teacher has students. Remove their enrollments first.");
        if (await unitOfWork.Repo<StudentExam>().AnyAsync(se => se.Exam.TeacherId == teacherId))
            return Result.Fail("Students already took this teacher's exams, so the teacher cannot be removed.");

        await chatService.DeleteTeacherGroupAsync(teacherId);

        var exams = await unitOfWork.Repo<Exam>().Query().Where(e => e.TeacherId == teacherId).ToListAsync();
        unitOfWork.Repo<Exam>().RemoveRange(exams);
        Teachers.Remove(teacher);
        await unitOfWork.SaveChangesAsync();
        return Result.Ok("Teacher removed.");
    }
}
