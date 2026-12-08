namespace Courses.DataAccess.Entities;

public class Exam : BaseEntity
{
    public string Title { get; set; } = string.Empty;

    /// <summary>Time limit in minutes.</summary>
    public int DurationMinutes { get; set; }

    /// <summary>Students can see and take the exam only while this is true.</summary>
    public bool IsOpen { get; set; }

    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
    public int TeacherId { get; set; }
    public Teacher Teacher { get; set; } = null!;

    public ICollection<Question> Questions { get; set; } = [];
    public ICollection<StudentExam> StudentExams { get; set; } = [];
}
