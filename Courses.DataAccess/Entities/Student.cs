namespace Courses.DataAccess.Entities;

public class Student : BaseEntity
{
    public string AppUserId { get; set; } = string.Empty;
    public AppUser AppUser { get; set; } = null!;

    public ICollection<StudentCourse> StudentCourses { get; set; } = [];
    public ICollection<StudentTeacher> StudentTeachers { get; set; } = [];
    public ICollection<StudentExam> StudentExams { get; set; } = [];
}
