namespace Courses.DataAccess.Entities;

public class StudentCourse : BaseEntity
{
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
    public bool IsPaid { get; set; }
}
