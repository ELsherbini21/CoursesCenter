namespace Courses.DataAccess.Entities;

public class Course : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public int TotalHoursPerMonth { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public decimal Price { get; set; }

    public ICollection<Teacher> Teachers { get; set; } = [];
    public ICollection<StudentCourse> StudentCourses { get; set; } = [];
    public ICollection<Exam> Exams { get; set; } = [];
}
