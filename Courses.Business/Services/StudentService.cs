using Courses.Business.Common;
using Courses.Business.Dtos;
using Courses.Business.Repositories;
using Courses.DataAccess.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Courses.Business.Services;

public interface IStudentService
{
    Task<List<StudentListItem>> GetAllAsync();
    Task<StudentDetails?> GetDetailsAsync(int id);
    Task<Result> EnrollAsync(int studentId, int courseId, int teacherId, bool isPaid);
    Task<Result> SetPaymentAsync(int studentId, int enrollmentId, bool isPaid);
    Task<Result> RemoveEnrollmentAsync(int studentId, int enrollmentId);
    Task<Result> DeleteAsync(int id, string actingAdminId);
}

public class StudentService(
    IUnitOfWork unitOfWork,
    UserManager<AppUser> userManager,
    IChatService chatService,
    IFileStorageService fileStorage) : IStudentService
{
    private IGenericRepository<Student> Students => unitOfWork.Repo<Student>();
    private IGenericRepository<StudentCourse> Enrollments => unitOfWork.Repo<StudentCourse>();

    public Task<List<StudentListItem>> GetAllAsync() =>
        Students.Query()
            .OrderBy(s => s.AppUser.FirstName)
            .Select(s => new StudentListItem(
                s.Id, s.AppUser.FirstName + " " + s.AppUser.LastName, s.AppUser.Email!, s.AppUser.PhoneNumber,
                s.AppUser.City.Name, s.StudentCourses.Count, s.StudentCourses.Count(sc => !sc.IsPaid),
                s.AppUser.ProfilePicturePath))
            .ToListAsync();

    public async Task<StudentDetails?> GetDetailsAsync(int id)
    {
        var student = await Students.Query().AsNoTracking()
            .Include(s => s.AppUser).ThenInclude(u => u.City)
            .FirstOrDefaultAsync(s => s.Id == id);
        if (student is null) return null;

        var enrollments = await Enrollments.Query()
            .Where(sc => sc.StudentId == id)
            .OrderBy(sc => sc.Course.Name)
            .Select(sc => new EnrollmentItem(
                sc.Id, sc.CourseId, sc.Course.Name,
                sc.Student.StudentTeachers
                    .Where(st => st.Teacher.CourseId == sc.CourseId)
                    .Select(st => st.Teacher.AppUser.FirstName + " " + st.Teacher.AppUser.LastName)
                    .FirstOrDefault() ?? "-",
                sc.IsPaid))
            .ToListAsync();

        // Courses the student can still join: not enrolled yet and with at least one teacher.
        var enrolledIds = enrollments.Select(e => e.CourseId).ToList();
        var teachers = await unitOfWork.Repo<Teacher>().Query()
            .Where(t => !enrolledIds.Contains(t.CourseId))
            .Select(t => new
            {
                t.Id,
                t.CourseId,
                CourseName = t.Course.Name,
                Name = t.AppUser.FirstName + " " + t.AppUser.LastName
            })
            .ToListAsync();

        var user = student.AppUser;
        return new StudentDetails(
            student.Id, user.Id, user.FullName, user.Email!, user.PhoneNumber, user.Age, user.City.Name,
            user.ProfilePicturePath, enrollments,
            [.. teachers.DistinctBy(t => t.CourseId).OrderBy(t => t.CourseName).Select(t => new Lookup(t.CourseId, t.CourseName))],
            [.. teachers.Select(t => new TeacherOption(t.Id, t.CourseId, t.Name))]);
    }

    public async Task<Result> EnrollAsync(int studentId, int courseId, int teacherId, bool isPaid)
    {
        var student = await Students.GetByIdAsync(studentId);
        if (student is null) return Result.Fail("Student not found.");
        if (!await unitOfWork.Repo<Teacher>().AnyAsync(t => t.Id == teacherId && t.CourseId == courseId))
            return Result.Fail("Choose a teacher who teaches this course.");
        if (await Enrollments.AnyAsync(sc => sc.StudentId == studentId && sc.CourseId == courseId))
            return Result.Fail("The student is already enrolled in this course.");

        await using var transaction = await unitOfWork.BeginTransactionAsync();

        Enrollments.Add(new StudentCourse { StudentId = studentId, CourseId = courseId, IsPaid = isPaid });
        unitOfWork.Repo<StudentTeacher>().Add(new StudentTeacher { StudentId = studentId, TeacherId = teacherId });
        await unitOfWork.SaveChangesAsync();
        await chatService.AddToTeacherGroupAsync(teacherId, student.AppUserId);

        await transaction.CommitAsync();
        return Result.Ok("Student enrolled.");
    }

    public async Task<Result> SetPaymentAsync(int studentId, int enrollmentId, bool isPaid)
    {
        // The student id is part of the search, so one student's page cannot change another student's rows.
        var enrollment = await Enrollments.Query()
            .FirstOrDefaultAsync(sc => sc.Id == enrollmentId && sc.StudentId == studentId);
        if (enrollment is null) return Result.Fail("Enrollment not found.");

        enrollment.IsPaid = isPaid;
        await unitOfWork.SaveChangesAsync();
        return Result.Ok("Payment updated.");
    }

    public async Task<Result> RemoveEnrollmentAsync(int studentId, int enrollmentId)
    {
        var enrollment = await Enrollments.Query()
            .Include(sc => sc.Student)
            .FirstOrDefaultAsync(sc => sc.Id == enrollmentId && sc.StudentId == studentId);
        if (enrollment is null) return Result.Fail("Enrollment not found.");

        // Only the links to teachers of THIS course, and only their chat groups.
        var links = await unitOfWork.Repo<StudentTeacher>().Query()
            .Where(st => st.StudentId == studentId && st.Teacher.CourseId == enrollment.CourseId)
            .ToListAsync();

        await using var transaction = await unitOfWork.BeginTransactionAsync();

        unitOfWork.Repo<StudentTeacher>().RemoveRange(links);
        Enrollments.Remove(enrollment);
        await unitOfWork.SaveChangesAsync();
        foreach (var link in links)
            await chatService.RemoveFromTeacherGroupAsync(link.TeacherId, enrollment.Student.AppUserId);

        await transaction.CommitAsync();
        return Result.Ok("Enrollment removed.");
    }

    /// <summary>Deletes the student AND the login account, with everything that belongs to them.</summary>
    public async Task<Result> DeleteAsync(int id, string actingAdminId)
    {
        var student = await Students.GetByIdAsync(id);
        if (student is null) return Result.Fail("Student not found.");
        var user = await userManager.FindByIdAsync(student.AppUserId);
        if (user is null) return Result.Fail("The account of this student was not found.");

        await using var transaction = await unitOfWork.BeginTransactionAsync();

        // Attempts are removed first (the database removes their answers). Enrollments cascade with the student.
        await unitOfWork.Repo<StudentExam>().Query().Where(se => se.StudentId == id).ExecuteDeleteAsync();
        Students.Remove(student);
        await unitOfWork.SaveChangesAsync();
        await chatService.PurgeUserAsync(user.Id, actingAdminId);

        var deleted = await userManager.DeleteAsync(user);
        if (!deleted.Succeeded)
            return Result.Fail("The account could not be deleted."); // leaving without commit rolls everything back

        await transaction.CommitAsync();
        fileStorage.Delete(user.ProfilePicturePath);
        return Result.Ok($"{user.FullName} was deleted.");
    }
}
