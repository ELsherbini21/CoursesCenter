namespace Courses.DataAccess.Entities;

public class Teacher : BaseEntity
{
    public string AppUserId { get; set; } = string.Empty;
    public AppUser AppUser { get; set; } = null!;
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;

    public ICollection<StudentTeacher> StudentTeachers { get; set; } = [];
    public ICollection<Exam> Exams { get; set; } = [];
}
